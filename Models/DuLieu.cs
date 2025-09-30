using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace Bai1.Models
{
    public class DuLieu
    {
        static string strcon = "Data Source=A109PC48\\CSSQL08; Database=QL_NhanSu; User ID=sa; Password=123; TrustServerCertificate=true;";
        SqlConnection con = new SqlConnection(strcon);
        public List<Employee> dsNV = new List<Employee>();
        public List<Department> dsPhongBan = new List<Department>();
        public DuLieu()
        {
            ThietLap_DSNV();
            ThietLap_DSPhongBan();
        }
        public void ThietLap_DSNV()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tbl_Employee", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                var em = new Employee();
                em.MaNV = int.Parse(dr["Id"].ToString());
                em.Ten = dr["Name"].ToString();
                em.GioiTinh = dr["Gender"].ToString();
                em.Tinh = dr["City"].ToString();
                em.MaPg = (int)dr["DeptId"];

                dsNV.Add(em);
            }
        }
        public void ThietLap_DSPhongBan()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tbl_Department", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                var phongBan = new Department();
                phongBan.MaPg = int.Parse(dr["DeptId"].ToString());
                phongBan.TenPhong = dr["Name"].ToString();

                dsPhongBan.Add(phongBan);
            }
        }

        public Department ChiTietPhongBan(int maPhong)
        {
            Department department = new Department();
            string sqlScript = String.Format("SELECT * FROM tbl_Department WHERE DeptId = {0}", maPhong);
            SqlDataAdapter da = new SqlDataAdapter(sqlScript, con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            department.MaPg = int.Parse(dt.Rows[0]["DeptId"].ToString());
            department.TenPhong = dt.Rows[0]["Name"].ToString();
            return department;
        }

        public bool ThemPhongBan(Department department)
        {
            bool result = false;
            string sqlScript = "INSERT INTO tbl_Department (DeptId, Name) VALUES(@MaPg, @TenPhong)";
            
            try
            {
                SqlCommand cmd = new SqlCommand(sqlScript, con);
                cmd.Parameters.AddWithValue("@MaPg", department.MaPg);
                cmd.Parameters.AddWithValue("@TenPhong", department.TenPhong);
                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    result = true;
                }
                catch (Exception ex)
                {
                   
                }
                finally
                {
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }
        public bool CapNhatPhongBan(Department department)
        {
            bool result = false;
            string sqlScript = "UPDATE tbl_Department SET Name = @TenPhong WHERE DeptId = @MaPg";

            try
            {
                SqlCommand cmd = new SqlCommand(sqlScript, con);
                cmd.Parameters.AddWithValue("@MaPg", department.MaPg);
                cmd.Parameters.AddWithValue("@TenPhong", department.TenPhong);
                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    result = true;
                }
                catch (Exception ex)
                {

                }
                finally
                {
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public bool XoaPhongBan(int MaPg)
        {
            bool result = false;
            string sqlScript = "DELETE FROM tbl_Department WHERE DeptId = @MaPg";

            try
            {
                SqlCommand cmd = new SqlCommand(sqlScript, con);
                cmd.Parameters.AddWithValue("@MaPg", MaPg);
                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    result = true;
                }
                catch (Exception ex)
                {

                }
                finally
                {
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public List<Employee> DanhSachNhanVienTheoMaPhong(int maPhong)
        {
            List<Employee> employees = new List<Employee>();
            string sqlScript = String.Format("SELECT * FROM tbl_Employee WHERE DeptId = {0}", maPhong);
            SqlDataAdapter da = new SqlDataAdapter(sqlScript, con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                var em = new Employee();
                em.MaNV = int.Parse(dr["Id"].ToString());
                em.Ten = dr["Name"].ToString();
                em.GioiTinh = dr["Gender"].ToString();
                em.Tinh = dr["City"].ToString();
                em.MaPg = (int)dr["DeptId"];

                employees.Add(em);
            }
            return employees;
        }
    }
}