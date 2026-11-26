using Microsoft.Data.SqlClient;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.DAL
{
    public class ServiceRequestDAL
    {
        private readonly string _cs;

        public ServiceRequestDAL(IConfiguration configuration)
        {
            _cs = configuration.GetConnectionString("CampusConnection")
                ?? throw new InvalidOperationException("CampusConnection string not found.");
        }

        public List<ServiceRequest> GetAll()
        {
            var list = new List<ServiceRequest>();
            using var con = new SqlConnection(_cs);
            const string query = "SELECT RequestId, StudentName, Department, ServiceType, Description, Priority, Status, RequestDate FROM ServiceRequests ORDER BY RequestId DESC";
            using var cmd = new SqlCommand(query, con);
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new ServiceRequest
                {
                    RequestId = Convert.ToInt32(dr["RequestId"]),
                    StudentName = dr["StudentName"].ToString() ?? string.Empty,
                    Department = dr["Department"].ToString() ?? string.Empty,
                    ServiceType = dr["ServiceType"].ToString() ?? string.Empty,
                    Description = dr["Description"].ToString() ?? string.Empty,
                    Priority = dr["Priority"].ToString() ?? "Medium",
                    Status = dr["Status"].ToString() ?? "Pending",
                    RequestDate = Convert.ToDateTime(dr["RequestDate"])
                });
            }
            return list;
        }

        public void Insert(ServiceRequest request)
        {
            using var con = new SqlConnection(_cs);
            const string query = @"
                INSERT INTO ServiceRequests (StudentName, Department, ServiceType, Description, Priority, Status)
                VALUES (@StudentName, @Department, @ServiceType, @Description, @Priority, @Status)";
            using var cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@StudentName", request.StudentName);
            cmd.Parameters.AddWithValue("@Department", request.Department);
            cmd.Parameters.AddWithValue("@ServiceType", request.ServiceType);
            cmd.Parameters.AddWithValue("@Description", request.Description);
            cmd.Parameters.AddWithValue("@Priority", string.IsNullOrWhiteSpace(request.Priority) ? "Medium" : request.Priority);
            cmd.Parameters.AddWithValue("@Status", "Pending");
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public int UpdateStatus(int id, string status)
        {
            using var con = new SqlConnection(_cs);
            const string query = "UPDATE ServiceRequests SET Status = @Status WHERE RequestId = @RequestId";
            using var cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@RequestId", id);
            con.Open();
            return cmd.ExecuteNonQuery();
        }
    }
}
