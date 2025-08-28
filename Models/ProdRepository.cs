using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace Productcrud.Models
{
    public class ProdRepository
    {
        string constr = ConfigurationManager.ConnectionStrings["getconn"].ToString();

        public void AddProd(ProductModel obj)
        {
            SqlConnection con = new SqlConnection(constr);
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_prod", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProdId", obj.ProdId);
                cmd.Parameters.AddWithValue("@Prodname", obj.Prodname);
                cmd.Parameters.AddWithValue("@Price", obj.Price);
                cmd.Parameters.AddWithValue("@Rating", obj.Rating);
                cmd.Parameters.AddWithValue("@Mfplace", obj.Mfplace);
                cmd.Parameters.AddWithValue("@MFDate", obj.MFDate);
                cmd.ExecuteNonQuery();
            }
            catch(SqlException ex)
            {
                throw new Exception("Allready exits this prodct");
            }
            finally
            {
                con.Close();
            }
        }
        public List<ProductModel> GetProducts()
        {
            SqlConnection con = new SqlConnection(constr);
            List<ProductModel> obj = new List<ProductModel>();
            SqlCommand com = new SqlCommand("sp_Display", con);
            com.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(com);
            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            con.Close();

            foreach(DataRow dr in dt.Rows)
            {
                obj.Add(new ProductModel()
                {
                    ProdId = Convert.ToInt32(dr["ProdId"]),
                    Prodname = Convert.ToString(dr["Prodname"]),
                    Price = Convert.ToInt32(dr["Price"]),
                    Rating = Convert.ToInt32(dr["Rating"]),
                    Mfplace = Convert.ToString(dr["Mfplace"]),
                    MFDate = Convert.ToDateTime(dr["MFDate"])
                });
            }
            return obj;
        } 
        public void UpdateProdDetails(ProductModel obj)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand com = new SqlCommand("sp_Updates", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@ProdID", obj.ProdId);
            com.Parameters.AddWithValue("@Prodname", obj.Prodname);
            com.Parameters.AddWithValue("@price", obj.Price);
            com.Parameters.AddWithValue("@Rating", obj.Rating);
            com.Parameters.AddWithValue("@Mfplace", obj.Mfplace);
            com.Parameters.AddWithValue("@MFDate", obj.MFDate);
            con.Open();
            com.ExecuteNonQuery();
            con.Close();

        }

        public void DeleteProduct(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand com = new SqlCommand("sp_Delete ", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@ProdId", id);
            con.Open();
            com.ExecuteNonQuery();
            con.Close();

         
        }
    }
}