
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;


namespace DAL
{
    public static class DbHelper
    {
        // Connection string is read once from config file and reused.
        private static readonly string _connectionString = ConfigurationManager
            .ConnectionStrings["ConnStr"]
            .ConnectionString;

        /// <summary>
        /// Executes a stored procedure that returns two result sets.
        /// </summary>
        /// <typeparam name="T1">Type of objects in the first result set.</typeparam>
        /// <typeparam name="T2">Type of the single object in the second result set.</typeparam>
        /// <param name="storedProcedureName">Stored procedure name to execute.</param>
        /// <param name="parameters">List of SQL parameters to pass to the procedure.</param>
        /// <param name="mapFirstResult">Mapping function for the first result set.</param>
        /// <param name="mapSecondResult">Mapping function for the second result set.</param>
        /// <returns>A tuple with a list of T1 from the first result and a single T2 from the second.</returns>
        public static (List<T1>, T2) ExecuteTwoResultSets<T1, T2>(
            string storedProcedureName,
            List<SqlParameter> parameters,
            Func<SqlDataReader, T1> mapFirstResult,
            Func<SqlDataReader, T2> mapSecondResult)
            where T1 : class
            where T2 : class, new()
        {
            var firstResults = new List<T1>();
            T2 secondResult = new T2();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(storedProcedureName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Add parameters to the command if any are provided.
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters.ToArray());

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // Read and map the first result set
                    while (reader.Read())
                    {
                        var item = mapFirstResult(reader);
                        if (item != null)
                            firstResults.Add(item);
                    }

                    // Move to the second result set and map a single result
                    if (reader.NextResult() && reader.Read())
                    {
                        secondResult = mapSecondResult(reader);
                    }
                }
            }

            return (firstResults, secondResult);
        }

        /// <summary>
        /// Asynchronously executes a stored procedure that returns a single result set.
        /// </summary>
        /// <typeparam name="T">Type of each item in the result list.</typeparam>
        /// <param name="storedProcedure">Stored procedure name to execute.</param>
        /// <param name="parameters">Key-value dictionary of SQL parameters.</param>
        /// <param name="mapFunction">Async mapping function to convert SqlDataReader to T.</param>
        /// <returns>A list of results of type T.</returns>
        public static async Task<List<T>> ExecuteReaderAsync<T>(
            string storedProcedure,
            Dictionary<string, object> parameters,
            Func<SqlDataReader, Task<T>> mapFunction)
        {
            var results = new List<T>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(storedProcedure, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }

                    await conn.OpenAsync().ConfigureAwait(false);

                    using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync().ConfigureAwait(false))
                        {
                            // ❗ VERY IMPORTANT: Await the map function
                            var item = await mapFunction(reader).ConfigureAwait(false);
                            results.Add(item);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                // Optionally log SQL-specific errors.
                throw new Exception($"Database operation failed in '{storedProcedure}': {sqlEx.Message}", sqlEx);
            }
            catch (Exception ex)
            {
                // Optionally log general errors.
                throw new Exception($"Unexpected error during database operation in '{storedProcedure}': {ex.Message}", ex);
            }

            return results;
        }

        /// <summary>
        /// Executes a stored procedure asynchronously that does not return a result set (e.g., INSERT, UPDATE, DELETE).
        /// </summary>
        /// <param name="storedProcedure">The name of the stored procedure to execute.</param>
        /// <param name="parameters">A dictionary of parameter names and values to pass to the stored procedure.</param>
        /// <returns>The number of rows affected by the command.</returns>
        /// <exception cref="Exception">Throws if any error occurs during database operation.</exception>
        public static async Task<int> ExecuteNonQueryAsync(
            string storedProcedure,
            Dictionary<string, object> parameters)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(storedProcedure, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }

                    await conn.OpenAsync();
                    return await cmd.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error executing stored procedure '{storedProcedure}': {ex.Message}", ex);
            }
        }


        public static async Task<(List<T1>, List<T2>)> ExecuteTwoListResultSetsAsync<T1, T2>(
    string storedProcedureName,
    List<SqlParameter> parameters,
    Func<SqlDataReader, T1> mapFirstResult,
    Func<SqlDataReader, T2> mapSecondResult)
    where T1 : class
    where T2 : class
        {
            var firstResults = new List<T1>();
            var secondResults = new List<T2>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(storedProcedureName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                    cmd.Parameters.AddRange(parameters.ToArray());

                await conn.OpenAsync();

                try
                {
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        // ✅ Read first result set
                        while (await reader.ReadAsync())
                        {
                            try
                            {
                                var item = mapFirstResult(reader);
                                if (item != null)
                                    firstResults.Add(item);
                            }
                            catch (Exception ex)
                            {
                                throw new Exception("Error during mapFirstResult: " + ex.Message, ex);
                            }
                        }

                        // ✅ Read second result set
                        if (await reader.NextResultAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                try
                                {
                                    var item = mapSecondResult(reader);
                                    if (item != null)
                                        secondResults.Add(item);
                                }
                                catch (Exception ex)
                                {
                                    throw new Exception("Error during mapSecondResult: " + ex.Message, ex);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // 🔴 This will hit if ExecuteReaderAsync or ReadAsync fails (before mapping)
                    throw new Exception("Error executing reader: " + ex.Message, ex);
                }
            }

            return (firstResults, secondResults);
        }


    }
}
