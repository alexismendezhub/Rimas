using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.DotNet.PlatformAbstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
//using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using Rimas.Application.ViewModels.iup;
using Rimas.Persistence.Entities.iup;
using Rimas.Persistence.UoW;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Rimas.Managers.iup
{
    public class UploadManager : IUploadManager
    {

        private string[] _fileHeader;
        private readonly ILogger<UploadManager> _logger;
        private readonly IConfiguration _configuration;
        IiUpUnitOfWork _iiUpUnitOfWork;
        private readonly IiUpRepository<Importdetail, int> _importDetailsRepo;
        private readonly IiUpRepository<Importsession, int> _importSessionsRepo;
        private readonly IiUpRepository<Persistence.Entities.iup.Platform, int> _platformRepo;
        private readonly IiUpRepository<Platformmapping, int> _platformMappingRepo;

        public UploadManager(IiUpUnitOfWork iiUpUnitOfWork
            , IConfiguration configuration
            , ILogger<UploadManager> logger)
        {
            _logger = logger;
            _configuration = configuration;
            _iiUpUnitOfWork = iiUpUnitOfWork;
            _importDetailsRepo = _iiUpUnitOfWork.Repository<Importdetail, int>();
            _importSessionsRepo = _iiUpUnitOfWork.Repository<Importsession, int>();
            _platformRepo = _iiUpUnitOfWork.Repository<Persistence.Entities.iup.Platform, int>();
            _platformMappingRepo = _iiUpUnitOfWork.Repository<Platformmapping, int>();
        }

        public IEnumerable<string> ReadLines(string path)
        {
            using (var reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    yield return line;
                }
            }
        }

        private async Task<List<string[]>> ReadCsv(string fileName, char delimiter = ';')
        {
            //string[] lines = ReadLines(fileName).ToList().ToArray(); 
            string[] lines = await System.IO.File.ReadAllLinesAsync(fileName, Encoding.ASCII);
            List<string[]> result = new List<string[]>();

            string line;
            bool hasQuotes = false;

            for (int l = 0; l < lines.Length; l++)
            {
                line = lines[l].Replace("\t", ",");
                hasQuotes = false;

                MatchCollection regexGroup2 = Regex.Matches(line, "(\\\")(.*?)(\\\")");
                if (regexGroup2.Count > 0)
                {
                    hasQuotes = true;
                    for (int g = 0; g < regexGroup2.Count; g++)
                    {
                        line = line.Replace(regexGroup2[g].Value, regexGroup2[g].Value.Replace(",", "<<|*|>>"));
                    }
                }

                string[] values = line.Split(delimiter);

                if (hasQuotes)
                {
                    for (int i = 0; i < values.Length; i++)
                    {
                        if (!string.IsNullOrWhiteSpace(values[i]))
                        {
                            values[i] = values[i].Replace("<<|*|>>", ",");

                        }
                    }
                }

                result.Add(values);

            }

            return result;
        }

        public async Task ProcessCsv(string userName, List<ColumnMappingVm> mappings)
        {
            try
            {
                DataTable destination = new DataTable();
                DataTable destinationDetails = new DataTable();
                string connetionString = null;
                SqlConnection connection;
                SqlDataAdapter adapter;
                SqlCommandBuilder cmdBuilder;
                DataSet ds = new DataSet();
                string sql = null;
                Int32 currentIndex = 0;
                Int32 processedCount = 0;

                var folderName = Path.Combine("cache", "temp");
                var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                if (!Directory.Exists(pathToSave))
                {
                    Directory.CreateDirectory(pathToSave);
                }

                var userSession = _importSessionsRepo.Get()
                    .FirstOrDefault(s => s.Username == userName);

                var platform = await _platformRepo.GetById((int)userSession.PlatformId);

                connetionString = _configuration.GetConnectionString("DefaultConnection");
                connection = new SqlConnection(connetionString);
                sql = String.Format("select * from {0} where id is null", platform.PlatformName.Replace(" ", "").ToLower().Trim());

                var fullPath = TemporaryFile(pathToSave); // Path.Combine(pathToSave, String.Format("{0}.csv", Guid.NewGuid().ToString()));
                var tmpPath = "";

                //var cmd = new SqlCommand("SHOW VARIABLES LIKE \"secure_file_priv\"", connection);
                //var adapter2 = new SqlDataAdapter(cmd);
                //var dt = new DataTable();

                //adapter2.Fill(dt);

                //if (dt != null && dt.Rows.Count > 0)
                //{
                    //tmpPath = dt.Rows[0]?["Value"]?.ToString() ?? "";

                    //if (!string.IsNullOrWhiteSpace(tmpPath.Trim()))
                    //{
                    //    fullPath = TemporaryFile(tmpPath); // Path.Combine(tmpPath, String.Format("{0}.csv", Guid.NewGuid().ToString()));

                    //    File.Create(fullPath);
                    //}
                //}

                var lines = await ReadCsv(userSession.FullPath, ',');

                if (lines.Count() == 0)
                {
                    return;
                }

                Importdetail importdetail = new Importdetail();

                //importdetail.Id = Guid.NewGuid().ToString();
                importdetail.FileName = userSession.FileName;
                importdetail.Year = userSession.Year;
                importdetail.Month = userSession.Month;
                importdetail.FullPath = fullPath;
                importdetail.PlatformId = (int)userSession.PlatformId;
                importdetail.SysCreatedBy = userName;
                importdetail.SysCreatedOn = DateTime.UtcNow;
                importdetail.RecordsCount = lines.Count() - 1;//less header
                importdetail.ProcessedRecordsCount = 0;
                importdetail.UploadCount = 0;
                importdetail.Status = "In progress";
                importdetail.FileDate = DateTime.Parse(string.Format("1/{0}/{1}", userSession.Month, userSession.Year));

                _importDetailsRepo.Insert(importdetail);
                _importDetailsRepo.Save();

                userSession.InportDetailsId = importdetail.Id;

                _importSessionsRepo.Update(userSession);
                _importSessionsRepo.Save();

                if (platform.PlatformName.ToLower().Contains("reference"))
                {
                    if (!DeleteReference(connetionString, platform))
                    {
                        throw new Exception(String.Format("An error has occured deleting the old {0}. Please try again and if the error happens again contact a System Administrator.", platform.PlatformName));
                    }
                }

                connection.Open();
                adapter = new SqlDataAdapter(sql, connection);
                cmdBuilder = new SqlCommandBuilder(adapter);
                adapter.Fill(ds);

                if (ds.Tables.Count > 0)
                {
                    destination = ds.Tables[0];
                }

                bool firstLine = true;

                foreach (var line in lines)
                {
                    if (!firstLine)
                    {
                        DataRow drNewDestination = destination.NewRow();
                        bool hasData = false;
                        bool hasException = false;

                        drNewDestination["Id"] = importdetail.Id + "-" + processedCount.ToString();
                        drNewDestination["ImportDetailsId"] = importdetail.Id;

                        foreach (DataColumn column in destination.Columns)
                        {
                            var mapping = mappings.FirstOrDefault(p => p.DestinationColumn == column.ColumnName);

                            if (mapping != null && mapping.SourceColumn != null)
                            {
                                var cellIndex = getCellIndex(mapping.SourceColumn, lines[0]);

                                if (cellIndex > -1)
                                {
                                    try
                                    {
                                        switch (column.DataType.Name)
                                        {
                                            case "String":
                                                drNewDestination[mapping.DestinationColumn] = line[cellIndex];
                                                break;
                                            case "Int32":
                                                if (!string.IsNullOrWhiteSpace(line[cellIndex]))
                                                {
                                                    int value = 0;
                                                    string currentValue = line[cellIndex].Replace(",", "").Replace("\"", "").Replace("$", "");

                                                    if (int.TryParse(currentValue, out value))
                                                    {
                                                        drNewDestination[mapping.DestinationColumn] = value;
                                                    }
                                                    else
                                                    {
                                                        throw new Exception(String.Format("Invalid value [{1}] in cell [{0}].", mapping.DestinationColumnText, currentValue));
                                                    }
                                                }
                                                else
                                                {
                                                    drNewDestination[mapping.DestinationColumn] = DBNull.Value;
                                                }

                                                break;
                                            case "Int64":
                                                if (!string.IsNullOrWhiteSpace(line[cellIndex]))
                                                {
                                                    long value = 0;
                                                    string currentValue = line[cellIndex].Replace(",", "").Replace("\"", "").Replace("$", "");

                                                    if (long.TryParse(currentValue, out value))
                                                    {
                                                        drNewDestination[mapping.DestinationColumn] = value;
                                                    }
                                                    else
                                                    {
                                                        throw new Exception(String.Format("Invalid value [{1}] in cell [{0}].", mapping.DestinationColumnText, currentValue));
                                                    }
                                                }
                                                else
                                                {
                                                    drNewDestination[mapping.DestinationColumn] = DBNull.Value;
                                                }

                                                break;
                                            case "Decimal":
                                                if (!string.IsNullOrWhiteSpace(line[cellIndex]))
                                                {
                                                    double value = 0;
                                                    string currentValue = line[cellIndex].Replace(",", "").Replace("\"", "").Replace("$", "");

                                                    if (double.TryParse(currentValue, out value))
                                                    {
                                                        drNewDestination[mapping.DestinationColumn] = value;
                                                    }
                                                    else
                                                    {
                                                        throw new Exception(String.Format("Invalid value [{1}] in cell [{0}].", mapping.DestinationColumnText, currentValue));
                                                    }
                                                }
                                                else
                                                {
                                                    drNewDestination[mapping.DestinationColumn] = DBNull.Value;
                                                }

                                                break;
                                            case "Double":
                                                if (!string.IsNullOrWhiteSpace(line[cellIndex]))
                                                {
                                                    double value = 0;
                                                    string currentValue = line[cellIndex].Replace(",", "").Replace("\"", "").Replace("$", "");

                                                    if (double.TryParse(currentValue, out value))
                                                    {
                                                        drNewDestination[mapping.DestinationColumn] = value;
                                                    }
                                                    else
                                                    {
                                                        throw new Exception(String.Format("Invalid value [{1}] in cell [{0}].", mapping.DestinationColumnText, currentValue));
                                                    }
                                                }
                                                else
                                                {
                                                    drNewDestination[mapping.DestinationColumn] = DBNull.Value;
                                                }

                                                break;
                                        }
                                        hasData = true;
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogError(ex, ex.Message ?? "");
                                        await AddErrorToDetail(importdetail, ex);
                                        hasException = true;
                                        break;
                                    }
                                }
                            }
                        }

                        if (hasData && !hasException)
                        {
                            destination.Rows.Add(drNewDestination);

                            currentIndex = currentIndex + 1;
                            processedCount = processedCount + 1;
                        }
                        else if (!hasException)
                        {
                            await AddErrorToDetail(userName, new Exception("NoNe of the columns match"));
                            break;
                        }
                        else if (hasException)
                        {
                            break;
                        }

                        if (currentIndex == 500)
                        {
                            currentIndex = 0;


                            //var csv = DataTableToCSV(destination);

                            //try
                            //{
                            //    File.AppendAllLines(fullPath, csv);

                            //}
                            //catch (Exception ex)
                            //{
                            //    //This will lock the execution until the file is ready
                            //    //TODO: Add some logic to make it async and cancelable
                            //    while (!IsFileReady(fullPath)) { }

                            //    File.AppendAllLines(fullPath, csv);

                            //}

                            //destination.Rows.Clear();

                            importdetail.ProcessedRecordsCount = processedCount;

                            _importDetailsRepo.Update(importdetail);
                            _importDetailsRepo.Save();
                        }

                    }
                    else
                    {
                        firstLine = false;
                    }
                }

                //var csv2 = DataTableToCSV(destination);

                //try
                //{
                //    File.AppendAllLines(fullPath, csv2);

                //}
                //catch (Exception ex)
                //{
                //    //This will lock the execution until the file is ready
                //    //TODO: Add some logic to make it async and cancelable
                //    while (!IsFileReady(fullPath)) { }

                //    File.AppendAllLines(fullPath, csv2);

                //}

                importdetail.ProcessedRecordsCount = processedCount;

                _importDetailsRepo.Update(importdetail);
                _importDetailsRepo.Save();

                var inserted = 0;

                //if (File.Exists(fullPath))
                //{
                //    var bl = new MySqlBulkLoader(connection);
                //    bl.TableName = string.Format("`{0}`", platform.PlatformName.Replace(" ", "").ToLower().Trim());
                //    bl.FieldTerminator = "\t";
                //    bl.LineTerminator = "\n";
                //    bl.FileName = fullPath;
                //    bl.NumberOfLinesToSkip = 0;
                //    bl.Local = true;

                //    inserted = bl.Load();
                //    Debug.Print(inserted + " rows inserted.");

                //    File.Delete(fullPath);
                //}

                inserted = BulkInsert(destination, platform.PlatformName.Replace(" ", "").ToLower().Trim(), connetionString);

                connection.Close();

                if (!importdetail.Status.ToLower().Equals("error"))
                {
                    importdetail.Status = "Completed";
                }

                importdetail.UploadCount = inserted;

                _importDetailsRepo.Update(importdetail);
                _importDetailsRepo.Save();

                if (File.Exists(importdetail.FullPath))
                {
                    File.Delete(importdetail.FullPath);
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message ?? "");
                await AddErrorToDetail(userName, ex);
            }
        }

        private bool DeleteReference(string connetionString, Persistence.Entities.iup.Platform platform)
        {
            try
            {
                using (SqlConnection deleteReferenceCnn = new SqlConnection(connetionString))
                {
                    var deleteReferenceSql = String.Format("delete from {0};", platform.PlatformName.Replace(" ", "").ToLower().Trim());

                    deleteReferenceCnn.Open();

                    using (SqlCommand deleteReferenceCmd = new SqlCommand(deleteReferenceSql, deleteReferenceCnn))
                    {
                        deleteReferenceCmd.CommandType = CommandType.Text;
                        deleteReferenceCmd.CommandText = deleteReferenceSql;
                        deleteReferenceCmd.CommandTimeout = 0;

                        deleteReferenceCmd.ExecuteNonQuery();

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.ToString());
            }

            return false;
        }

        public static bool IsFileReady(string filename)
        {
            // If the file can be opened for exclusive access it means that the file
            // is no longer locked by another process.
            try
            {
                if (File.Exists(filename))
                {
                    long length = 0;
                    using (FileStream inputStream = File.Open(filename, FileMode.Open, FileAccess.Read, FileShare.None))
                    {

                        length = inputStream.Length;
                        inputStream.Close();
                        inputStream.Dispose();

                        return length > 0;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public string TemporaryFile(string directory)
        {
            return Path.Combine(directory, Path.GetRandomFileName());
        }

        private async Task AddErrorToDetail(Importdetail detail, Exception ex)
        {
            if (detail != null)
            {
                var errors = new List<string>();

                if (detail.Error != null && detail.Error.Trim() != "")
                {
                    errors = JsonConvert.DeserializeObject<List<string>>(detail.Error);
                }

                errors.Add(ex.Message);
                detail.Error = JsonConvert.SerializeObject(errors);
                detail.Status = "Error";

                _importDetailsRepo.Update(detail);
                _importDetailsRepo.Save();

                var platform = await _platformRepo.GetById(detail.PlatformId);

                if (platform != null)
                {
                    using (var cnn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                    {
                        cnn.Open();
                        using (var cmd = new SqlCommand(String.Format("DELETE FROM {0} WHERE ImportDetailsId='{1}';", platform.PlatformName.Replace(" ", "").ToLower().Trim(), detail.Id), cnn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        private async Task AddErrorToDetail(string userName, Exception ex)
        {
            var session = _importSessionsRepo.Get()
                .FirstOrDefault(p => p.Username == userName);

            var detail = await _importDetailsRepo.GetById((int)session.InportDetailsId);

            await AddErrorToDetail(detail, ex);
        }

        private int getCellIndex(string cellName, string[] header)
        {
            return header.ToList().FindIndex(p => p.ToLower().Replace(" ", "").Trim() == cellName.ToLower().Trim());
        }

        private List<string> DataTableToCSV(DataTable dt)
        {
            List<string> lines = new List<string>();
            StringBuilder line = new StringBuilder();

            try
            {
                List<string> columnNames = dt.Columns
                    .Cast<DataColumn>()
                    .Select(c => c.ColumnName)
                    .ToList();

                //lines.Add(string.Join(",", columnNames));

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow row = dt.Rows[i];

                    bool first = true;
                    line = new StringBuilder();

                    foreach (DataColumn column in dt.Columns)
                    {
                        var value = "";

                        switch (column.DataType.Name)
                        {
                            case "String":
                                value = (row[column.ColumnName]?.ToString() ?? "");
                                break;
                            case "Int32":
                                value = (row[column.ColumnName]?.ToString() ?? "").Replace(",", "").Replace("\"", "").Replace("$", "");
                                break;
                            case "Decimal":
                                value = (row[column.ColumnName]?.ToString() ?? "").Replace(",", "").Replace("\"", "").Replace("$", "");
                                break;
                            case "Double":
                                value = (row[column.ColumnName]?.ToString() ?? "").Replace(",", "").Replace("\"", "").Replace("$", "");
                                break;
                        }

                        if (!first)
                        {
                            line.Append("\t");
                        }

                        line.Append(value);
                        first = false;
                    }

                    lines.Add(line.ToString());

                    row = null;
                }

                return lines;

            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                lines = null;
            }

        }

        public async Task<UploadDetailsVm> CreateDetails(string fullPath, string fileName, int platformId, int year, int month, string userName)
        {
            try
            {
                DataTable destination = new DataTable();
                DataTable destinationDetails = new DataTable();
                string connetionString = null;
                SqlConnection connection;
                SqlDataAdapter adapter;
                SqlCommandBuilder cmdBuilder;
                DataSet ds = new DataSet();
                string sql = null;
                Int32 currentIndex = 0;
                var platform = await _platformRepo.GetById(platformId);
                var platformMappings = await _platformMappingRepo.Get()
                    .Where(p => p.PlatformId == platformId)
                    .ToListAsync();

                List<ColumnMappingVm> mappings = new List<ColumnMappingVm>();
                List<SelectListItem> sources = new List<SelectListItem>();

                connetionString = _configuration.GetConnectionString("DefaultConnection");
                connection = new SqlConnection(connetionString);
                sql = String.Format("select * from {0} where id is null", platform.PlatformName.Replace(" ", "").ToLower().Trim());

                var lines = await ReadCsv(fullPath, ',');

                if (lines.Count() == 0)
                {
                    return new UploadDetailsVm();
                }

                connection.Open();
                adapter = new SqlDataAdapter(sql, connection);
                cmdBuilder = new SqlCommandBuilder(adapter);
                adapter.Fill(ds);
                connection.Close();

                if (ds.Tables.Count > 0)
                {
                    destination = ds.Tables[0];
                }

                foreach (Platformmapping platformMapping in platformMappings)
                {
                    var cellIndex = getCellIndex(platformMapping.PlatformValue.Replace(" ", "").Trim(), lines[0]);
                    var mapping = new ColumnMappingVm();

                    mapping.DestinationColumnText = platformMapping.PlatformValue;
                    mapping.DestinationColumn = platformMapping.DatabaseField;

                    if (cellIndex > -1)
                    {
                        mapping.SourceColumnText = platformMapping.PlatformValue;
                        mapping.SourceColumn = platformMapping.DatabaseField;
                    }

                    mappings.Add(mapping);
                }

                sources = lines[0]
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(p => new SelectListItem() { Text = p, Value = p.ToString().Replace(" ", "").Trim() })
                    .ToList();

                UploadDetailsVm result = new UploadDetailsVm();

                //result.Id = ;
                result.FileName = fileName;
                result.Mappings = mappings;
                result.Sources = sources;

                var userSession = _importSessionsRepo.Get()
                    .FirstOrDefault(s => s.Username == userName);

                if (userSession != null)
                {
                    if (!string.IsNullOrEmpty(userSession.FullPath) && userSession.FullPath != fullPath)
                    {
                        if (File.Exists(userSession.FullPath))
                        {
                            File.Delete(userSession.FullPath);
                        }
                    }
                    userSession.SourcesJson = JsonConvert.SerializeObject(sources);
                    userSession.MappingsJson = JsonConvert.SerializeObject(mappings);
                    //userSession.InportDetailsId = ;
                    userSession.FileName = fileName;
                    userSession.Username = userName;
                    userSession.Year = year;
                    userSession.Month = month;
                    userSession.FullPath = fullPath;
                    userSession.PlatformId = platformId;

                    _importSessionsRepo.Update(userSession);
                    _importSessionsRepo.Save();
                }
                else
                {
                    Importsession importsession = new Importsession();

                    //importsession.Id = Guid.NewGuid().ToString();
                    importsession.SourcesJson = JsonConvert.SerializeObject(sources);
                    importsession.MappingsJson = JsonConvert.SerializeObject(mappings);
                    //importsession.InportDetailsId = ;
                    importsession.FileName = fileName;
                    importsession.Username = userName;
                    importsession.Year = year;
                    importsession.Month = month;
                    importsession.FullPath = fullPath;
                    importsession.PlatformId = platformId;

                    _importSessionsRepo.Insert(importsession);
                    _importSessionsRepo.Save();
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.ToString());
            }

            return new UploadDetailsVm();
        }

        public async Task<UploadDetailsVm> UpdateDetails(int year, int month, string userName)
        {
            try
            {
                var userSession = _importSessionsRepo.Get()
                    .FirstOrDefault(s => s.Username == userName);

                UploadDetailsVm result = new UploadDetailsVm();

                if (userSession != null)
                {
                    userSession.Year = year;
                    userSession.Month = month;


                    _importSessionsRepo.Update(userSession);
                    _importSessionsRepo.Save();

                    result.Sources = JsonConvert.DeserializeObject<List<SelectListItem>>(userSession.SourcesJson).OrderBy(p => p.Text).ToList();
                    result.Mappings = JsonConvert.DeserializeObject<List<ColumnMappingVm>>(userSession.MappingsJson);
                    result.FileName = userSession.FileName ?? "";
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.ToString());
            }

            return new UploadDetailsVm();
        }

        public async Task<UploadDetailsVm> GetDetails(string userName)
        {
            try
            {
                UploadDetailsVm result = new UploadDetailsVm();

                Importsession importsession = _importSessionsRepo.Get()
                    .FirstOrDefault(p => p.Username == userName);

                if (importsession != null)
                {
                    result.Id = (int)(importsession.InportDetailsId ?? 0);
                    result.Sources = JsonConvert.DeserializeObject<List<SelectListItem>>(importsession.SourcesJson).OrderBy(p => p.Text).ToList();
                    result.Mappings = JsonConvert.DeserializeObject<List<ColumnMappingVm>>(importsession.MappingsJson);
                    result.FileName = importsession.FileName;
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.ToString());
            }

            return new UploadDetailsVm();
        }

        public async Task<UploadStatusVm> GetStatus(int detailId)
        {
            UploadStatusVm result = new UploadStatusVm();
            var details = await _importDetailsRepo.GetById(detailId);

            result.DetailsId = details.Id;
            result.FileName = details.FileName;
            result.RecordsCount = (int)details.RecordsCount;
            result.ProcessedRecordsCount = (int)details.ProcessedRecordsCount;
            result.BatchesCount = (int)Math.Floor((decimal)((int)details.RecordsCount / 10000));
            result.ProcessedBatchesCount = (int)Math.Ceiling((decimal)((int)details.ProcessedRecordsCount / 10000));

            if (details.Error != null && details.Error.Trim() != "")
            {
                result.Errors = JsonConvert.DeserializeObject<List<string>>(details.Error);
            }


            return result;
        }

        public async Task<List<ImportdetailVm>> GetActiveUploads()
        {
            var result = _importDetailsRepo.Get()
                .Where(p => (string)p.Status == "In progress")
                .OrderBy(p => p.SysCreatedOn)
                .Select(p => p.Cast<ImportdetailVm>())
                .ToList();

            return result;
        }

        public async Task<bool> Delete(int id)
        {
            try
            {
                string connetionString = "";
                string sql = "";

                connetionString = _configuration.GetConnectionString("DefaultConnection");

                var importdetails = await _importDetailsRepo.GetById(id);

                if (importdetails != null)
                {
                    var platform = await _platformRepo.GetById(importdetails.PlatformId);

                    if (platform != null)
                    {
                        if (DeleteRecords(id, platform))
                        {
                            using (SqlConnection cnn = new SqlConnection(connetionString))
                            {
                                sql = String.Format("delete from importdetails where Id = '{0}';", id);

                                cnn.Open();

                                using (SqlCommand cmd = new SqlCommand(sql, cnn))
                                {
                                    cmd.CommandType = CommandType.Text;
                                    cmd.CommandText = sql;
                                    cmd.CommandTimeout = 0;

                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.ToString());
                return false;
            }

            return true;
        }

        public bool DeleteRecords(int id, Persistence.Entities.iup.Platform platform)
        {
            try
            {
                string connetionString = "";
                string sql = "";

                connetionString = _configuration.GetConnectionString("DefaultConnection");

                using (SqlConnection cnn = new SqlConnection(connetionString))
                {
                    sql = String.Format("delete from {0} where ImportDetailsId = '{1}';", platform.PlatformName.Replace(" ", "").ToLower().Trim(), id);

                    cnn.Open();

                    using (SqlCommand cmd = new SqlCommand(sql, cnn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = sql;
                        cmd.CommandTimeout = 0;

                        cmd.ExecuteNonQuery();

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.ToString());
            }

            return false;
        }

        public int BulkInsert(DataTable dt, string tableName, string connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // make sure to enable triggers
                // more on triggers in next post
                SqlBulkCopy bulkCopy =
                    new SqlBulkCopy
                    (
                    connection,
                    SqlBulkCopyOptions.TableLock |
                    SqlBulkCopyOptions.FireTriggers |
                    SqlBulkCopyOptions.UseInternalTransaction,
                null
                    );

                // set the destination table name
                bulkCopy.DestinationTableName = tableName;
                bulkCopy.BulkCopyTimeout = 0;

                //ADD COLUMN MAPPING
                foreach (DataColumn col in dt.Columns)
                {
                    bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                }

                connection.Open();

                // write the data in the "dataTable"
                bulkCopy.WriteToServer(dt);
                connection.Close();

                return bulkCopy.RowsCopied;
            }
            // reset
            //this.dataTable.Clear();

            return 0;
        }
    }

}