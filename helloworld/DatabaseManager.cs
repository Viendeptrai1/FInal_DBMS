using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace helloworld
{
    /// <summary>
    /// Class quản lý kết nối và thao tác với database sử dụng ADO.NET
    /// </summary>
    public class DatabaseManager : IDisposable
    {
        #region Fields
        private SqlConnection _connection;
        private SqlTransaction _transaction;
        private readonly string _connectionString;
        private bool _disposed = false;
        #endregion

        #region Constructor
        /// <summary>
        /// Khởi tạo DatabaseManager với connection string từ App.config
        /// </summary>
        public DatabaseManager()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["helloworld.Properties.Settings.QuanLyNhapHangConnectionString"]?.ConnectionString;
            if (string.IsNullOrEmpty(_connectionString))
                throw new InvalidOperationException("Không tìm thấy connection string trong App.config");
        }

        /// <summary>
        /// Khởi tạo DatabaseManager với connection string tùy chỉnh
        /// </summary>
        /// <param name="connectionString">Connection string tùy chỉnh</param>
        public DatabaseManager(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }
        #endregion

        #region Connection Management
        /// <summary>
        /// Mở kết nối database
        /// </summary>
        public void OpenConnection()
        {
            if (_connection?.State == ConnectionState.Open)
                return;

            try
            {
                _connection = new SqlConnection(_connectionString);
                _connection.Open();
            }
            catch (SqlException ex)
            {
                throw new DatabaseException("Lỗi kết nối database", ex);
            }
        }

        /// <summary>
        /// Mở kết nối database bất đồng bộ
        /// </summary>
        public async Task OpenConnectionAsync()
        {
            if (_connection?.State == ConnectionState.Open)
                return;

            try
            {
                _connection = new SqlConnection(_connectionString);
                await _connection.OpenAsync();
            }
            catch (SqlException ex)
            {
                throw new DatabaseException("Lỗi kết nối database", ex);
            }
        }

        /// <summary>
        /// Đóng kết nối database
        /// </summary>
        public void CloseConnection()
        {
            if (_connection?.State == ConnectionState.Open)
            {
                _connection.Close();
            }
        }

        /// <summary>
        /// Kiểm tra trạng thái kết nối
        /// </summary>
        public bool IsConnected => _connection?.State == ConnectionState.Open;
        #endregion

        #region Transaction Management
        /// <summary>
        /// Bắt đầu transaction
        /// </summary>
        public void BeginTransaction()
        {
            if (_connection?.State != ConnectionState.Open)
                OpenConnection();

            _transaction = _connection.BeginTransaction();
        }

        /// <summary>
        /// Bắt đầu transaction với isolation level
        /// </summary>
        /// <param name="isolationLevel">Isolation level</param>
        public void BeginTransaction(IsolationLevel isolationLevel)
        {
            if (_connection?.State != ConnectionState.Open)
                OpenConnection();

            _transaction = _connection.BeginTransaction(isolationLevel);
        }

        /// <summary>
        /// Commit transaction
        /// </summary>
        public void CommitTransaction()
        {
            if (_transaction != null)
            {
                _transaction.Commit();
                _transaction.Dispose();
                _transaction = null;
            }
        }

        /// <summary>
        /// Rollback transaction
        /// </summary>
        public void RollbackTransaction()
        {
            if (_transaction != null)
            {
                _transaction.Rollback();
                _transaction.Dispose();
                _transaction = null;
            }
        }

        /// <summary>
        /// Kiểm tra có đang trong transaction không
        /// </summary>
        public bool InTransaction => _transaction != null;
        #endregion

        #region Execute Methods
        /// <summary>
        /// Thực thi câu lệnh SQL không trả về dữ liệu
        /// </summary>
        /// <param name="sql">Câu lệnh SQL</param>
        /// <param name="parameters">Tham số</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            if (string.IsNullOrEmpty(sql))
                throw new ArgumentException("SQL không được để trống", nameof(sql));

            try
            {
                if (_connection?.State != ConnectionState.Open)
                    OpenConnection();

                using (var command = new SqlCommand(sql, _connection, _transaction))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    return command.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException($"Lỗi thực thi SQL: {sql}", ex);
            }
        }

        /// <summary>
        /// Thực thi câu lệnh SQL không trả về dữ liệu (bất đồng bộ)
        /// </summary>
        /// <param name="sql">Câu lệnh SQL</param>
        /// <param name="parameters">Tham số</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public async Task<int> ExecuteNonQueryAsync(string sql, params SqlParameter[] parameters)
        {
            if (string.IsNullOrEmpty(sql))
                throw new ArgumentException("SQL không được để trống", nameof(sql));

            try
            {
                if (_connection?.State != ConnectionState.Open)
                    await OpenConnectionAsync();

                using (var command = new SqlCommand(sql, _connection, _transaction))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    return await command.ExecuteNonQueryAsync();
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException($"Lỗi thực thi SQL: {sql}", ex);
            }
        }

        /// <summary>
        /// Thực thi câu lệnh SQL trả về giá trị đơn
        /// </summary>
        /// <param name="sql">Câu lệnh SQL</param>
        /// <param name="parameters">Tham số</param>
        /// <returns>Giá trị trả về</returns>
        public object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            if (string.IsNullOrEmpty(sql))
                throw new ArgumentException("SQL không được để trống", nameof(sql));

            try
            {
                if (_connection?.State != ConnectionState.Open)
                    OpenConnection();

                using (var command = new SqlCommand(sql, _connection, _transaction))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    return command.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException($"Lỗi thực thi SQL: {sql}", ex);
            }
        }

        /// <summary>
        /// Thực thi câu lệnh SQL trả về giá trị đơn (bất đồng bộ)
        /// </summary>
        /// <param name="sql">Câu lệnh SQL</param>
        /// <param name="parameters">Tham số</param>
        /// <returns>Giá trị trả về</returns>
        public async Task<object> ExecuteScalarAsync(string sql, params SqlParameter[] parameters)
        {
            if (string.IsNullOrEmpty(sql))
                throw new ArgumentException("SQL không được để trống", nameof(sql));

            try
            {
                if (_connection?.State != ConnectionState.Open)
                    await OpenConnectionAsync();

                using (var command = new SqlCommand(sql, _connection, _transaction))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    return await command.ExecuteScalarAsync();
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException($"Lỗi thực thi SQL: {sql}", ex);
            }
        }
        #endregion

        #region Data Retrieval Methods
        /// <summary>
        /// Thực thi câu lệnh SQL trả về DataTable
        /// </summary>
        /// <param name="sql">Câu lệnh SQL</param>
        /// <param name="parameters">Tham số</param>
        /// <returns>DataTable chứa dữ liệu</returns>
        public DataTable ExecuteDataTable(string sql, params SqlParameter[] parameters)
        {
            if (string.IsNullOrEmpty(sql))
                throw new ArgumentException("SQL không được để trống", nameof(sql));

            try
            {
                if (_connection?.State != ConnectionState.Open)
                    OpenConnection();

                using (var command = new SqlCommand(sql, _connection, _transaction))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    using (var adapter = new SqlDataAdapter(command))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException($"Lỗi thực thi SQL: {sql}", ex);
            }
        }

        /// <summary>
        /// Thực thi câu lệnh SQL trả về DataTable (bất đồng bộ)
        /// </summary>
        /// <param name="sql">Câu lệnh SQL</param>
        /// <param name="parameters">Tham số</param>
        /// <returns>DataTable chứa dữ liệu</returns>
        public async Task<DataTable> ExecuteDataTableAsync(string sql, params SqlParameter[] parameters)
        {
            if (string.IsNullOrEmpty(sql))
                throw new ArgumentException("SQL không được để trống", nameof(sql));

            try
            {
                if (_connection?.State != ConnectionState.Open)
                    await OpenConnectionAsync();

                using (var command = new SqlCommand(sql, _connection, _transaction))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    using (var adapter = new SqlDataAdapter(command))
                    {
                        var dataTable = new DataTable();
                        await Task.Run(() => adapter.Fill(dataTable));
                        return dataTable;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException($"Lỗi thực thi SQL: {sql}", ex);
            }
        }

        /// <summary>
        /// Thực thi câu lệnh SQL trả về DataReader
        /// </summary>
        /// <param name="sql">Câu lệnh SQL</param>
        /// <param name="parameters">Tham số</param>
        /// <returns>SqlDataReader</returns>
        public SqlDataReader ExecuteReader(string sql, params SqlParameter[] parameters)
        {
            if (string.IsNullOrEmpty(sql))
                throw new ArgumentException("SQL không được để trống", nameof(sql));

            try
            {
                if (_connection?.State != ConnectionState.Open)
                    OpenConnection();

                var command = new SqlCommand(sql, _connection, _transaction);
                if (parameters != null)
                    command.Parameters.AddRange(parameters);

                return command.ExecuteReader();
            }
            catch (SqlException ex)
            {
                throw new DatabaseException($"Lỗi thực thi SQL: {sql}", ex);
            }
        }
        #endregion

        #region Stored Procedure Methods
        /// <summary>
        /// Thực thi stored procedure không trả về dữ liệu
        /// </summary>
        /// <param name="procedureName">Tên stored procedure</param>
        /// <param name="parameters">Tham số</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int ExecuteStoredProcedure(string procedureName, params SqlParameter[] parameters)
        {
            if (string.IsNullOrEmpty(procedureName))
                throw new ArgumentException("Tên stored procedure không được để trống", nameof(procedureName));

            try
            {
                if (_connection?.State != ConnectionState.Open)
                    OpenConnection();

                using (var command = new SqlCommand(procedureName, _connection, _transaction))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    return command.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException($"Lỗi thực thi stored procedure: {procedureName}", ex);
            }
        }

        /// <summary>
        /// Thực thi stored procedure trả về DataTable
        /// </summary>
        /// <param name="procedureName">Tên stored procedure</param>
        /// <param name="parameters">Tham số</param>
        /// <returns>DataTable chứa dữ liệu</returns>
        public DataTable ExecuteStoredProcedureDataTable(string procedureName, params SqlParameter[] parameters)
        {
            if (string.IsNullOrEmpty(procedureName))
                throw new ArgumentException("Tên stored procedure không được để trống", nameof(procedureName));

            try
            {
                if (_connection?.State != ConnectionState.Open)
                    OpenConnection();

                using (var command = new SqlCommand(procedureName, _connection, _transaction))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    using (var adapter = new SqlDataAdapter(command))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException($"Lỗi thực thi stored procedure: {procedureName}", ex);
            }
        }

        /// <summary>
        /// Thực thi stored procedure trả về giá trị đơn
        /// </summary>
        /// <param name="procedureName">Tên stored procedure</param>
        /// <param name="parameters">Tham số</param>
        /// <returns>Giá trị trả về</returns>
        public object ExecuteStoredProcedureScalar(string procedureName, params SqlParameter[] parameters)
        {
            if (string.IsNullOrEmpty(procedureName))
                throw new ArgumentException("Tên stored procedure không được để trống", nameof(procedureName));

            try
            {
                if (_connection?.State != ConnectionState.Open)
                    OpenConnection();

                using (var command = new SqlCommand(procedureName, _connection, _transaction))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    return command.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                throw new DatabaseException($"Lỗi thực thi stored procedure: {procedureName}", ex);
            }
        }
        #endregion

        #region Parameter Helper Methods
        /// <summary>
        /// Tạo SqlParameter với tên và giá trị
        /// </summary>
        /// <param name="parameterName">Tên tham số</param>
        /// <param name="value">Giá trị</param>
        /// <returns>SqlParameter</returns>
        public static SqlParameter CreateParameter(string parameterName, object value)
        {
            return new SqlParameter(parameterName, value ?? DBNull.Value);
        }

        /// <summary>
        /// Tạo SqlParameter với tên, giá trị và kiểu dữ liệu
        /// </summary>
        /// <param name="parameterName">Tên tham số</param>
        /// <param name="value">Giá trị</param>
        /// <param name="dbType">Kiểu dữ liệu</param>
        /// <returns>SqlParameter</returns>
        public static SqlParameter CreateParameter(string parameterName, object value, SqlDbType dbType)
        {
            var parameter = new SqlParameter(parameterName, dbType);
            parameter.Value = value ?? DBNull.Value;
            return parameter;
        }

        /// <summary>
        /// Tạo SqlParameter với tên, giá trị, kiểu dữ liệu và kích thước
        /// </summary>
        /// <param name="parameterName">Tên tham số</param>
        /// <param name="value">Giá trị</param>
        /// <param name="dbType">Kiểu dữ liệu</param>
        /// <param name="size">Kích thước</param>
        /// <returns>SqlParameter</returns>
        public static SqlParameter CreateParameter(string parameterName, object value, SqlDbType dbType, int size)
        {
            var parameter = new SqlParameter(parameterName, dbType, size);
            parameter.Value = value ?? DBNull.Value;
            return parameter;
        }
        #endregion

        #region Utility Methods
        /// <summary>
        /// Kiểm tra kết nối database
        /// </summary>
        /// <returns>True nếu kết nối thành công</returns>
        public bool TestConnection()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Lấy thông tin server và database
        /// </summary>
        /// <returns>Thông tin server</returns>
        public string GetServerInfo()
        {
            try
            {
                if (_connection?.State != ConnectionState.Open)
                    OpenConnection();

                return $"Server: {_connection.DataSource}, Database: {_connection.Database}";
            }
            catch
            {
                return "Không thể lấy thông tin server";
            }
        }
        #endregion

        #region IDisposable Implementation
        /// <summary>
        /// Giải phóng tài nguyên
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Giải phóng tài nguyên
        /// </summary>
        /// <param name="disposing">Có đang trong quá trình dispose không</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _transaction?.Dispose();
                    _connection?.Dispose();
                }
                _disposed = true;
            }
        }
        #endregion
    }

    /// <summary>
    /// Exception tùy chỉnh cho database operations
    /// </summary>
    public class DatabaseException : Exception
    {
        public DatabaseException(string message) : base(message) { }
        public DatabaseException(string message, Exception innerException) : base(message, innerException) { }
    }
}
