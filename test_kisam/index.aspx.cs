using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using System.Web.SessionState;


namespace test_kisam
{
    public partial class index : System.Web.UI.Page
    {
        

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception ex)
            {
                Response.Write(ex.ToString());
            }
        }

        protected void b1_Click(object sender, EventArgs e)
        {
            try
            {
                if (Page.IsValid)
                {
                    if ((tblogin.Text.Trim().ToLower()=="sistemas")&&(tbpass.Text.Trim().ToLower()=="autoline23"))
                    {
                        FormsAuthentication.RedirectFromLoginPage(tblogin.Text, false);
                        Response.Redirect("~/aspx/manager.aspx");
                    }
                    else
                    {
                        laberror.Text = "log o pass incorrecto";
                    }
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }

        }





        //CODIGO VIEJO

        /***********************************************
         <div>
            <asp:TextBox ID="t1" runat="server"></asp:TextBox><br />
            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" />
            <asp:GridView ID="gv" runat="server" onrowdatabound="data_enlace"></asp:GridView>
        </div>
        ****************************************/



        /*******************************************************
       
        using System.Data;
using System.Data.SqlClient;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Text;
using System.Text.RegularExpressions;

         
        string cns,sql,valores,cad;
        private SqlConnection cnx;
        private OdbcConnection conn;
        public DataTable dt1,dt2,dt3;
        
        SqlCommand sqlCmd1;
        SqlDataAdapter sqlDa1;

        OdbcCommand sqlCmd2;        
        OdbcDataAdapter sqlDa2;

         protected void Button1_Click(object sender, EventArgs e)
        {
            
        }
       
        ////////////////////////////////////////////////////////////////////////////////////
                int i, j, k, l;
                string[] lascolumnas, lostipos;

                cns = "Data Source=VWCORPER2012\\ERSQL2017; Initial Catalog = autoline_mb_gonza; User ID = dukard_db; Password = ansinas8;";
                cnx = new SqlConnection(cns);
                cnx.Open();
                Response.Write("sqlserver autoline_mb_gonza,  conexion status= " + (cnx.State == ConnectionState.Open).ToString() + "<br/><br/>");

                conn = new OdbcConnection();
                conn.ConnectionString = "DSN=C1Mbenz;Uid=10PORVAZ;Pwd=Cdkmex123;DRIVER=KISAM ODBC driver;SERVER=192.168.11.61,790;DBNAME=CarOne;";
                conn.Open();
                Response.Write("base de datos kisam gonzalitos,  conexion status= " + (conn.State == ConnectionState.Open).ToString() + "<br/><br/>");
                Response.Write("leyendo tabla: struc_tabla <br/><br/><br/>");

                // dt1==>tablas
                sql = "select * from struc_tabla order by indice";
                sqlCmd1 = new SqlCommand(sql, cnx);
                sqlDa1 = new SqlDataAdapter(sqlCmd1);
                dt1 = new DataTable();
                sqlDa1.Fill(dt1);
                sqlCmd1.Dispose();
                sqlCmd1 = null;
                sqlDa1.Dispose();
                sqlDa1 = null;

                // loop para tablas
                for (i = 0; i < dt1.Rows.Count; i++)
                {
                    if(dt1.Rows[i][3].ToString().Trim()==t1.Text.Trim())
                    {
                        Response.Write("<br/><br/><br/> borrando tabla: " + dt1.Rows[i][3].ToString().Trim() + " en sqlserver <br/>");
                        sql = "IF OBJECT_ID('" + dt1.Rows[i][3].ToString().Trim() + "', 'U') IS NOT NULL DROP TABLE " + dt1.Rows[i][3].ToString().Trim();
                        sqlCmd1 = new SqlCommand(sql, cnx);
                        sqlCmd1.ExecuteNonQuery();
                        sqlCmd1.Dispose();
                        sqlCmd1 = null;
                        lascolumnas = Regex.Split(dt1.Rows[i][4].ToString().Trim(), ",");
                        lostipos = Regex.Split(dt1.Rows[i][5].ToString().Trim(), ",");
                        Response.Write("creando tabla: " + dt1.Rows[i][3].ToString().Trim() + " en sqlserver <br/>");
                        sql = "create table " + dt1.Rows[i][3].ToString().Trim() + " (";

                        for (j = 0; j < lascolumnas.Length; j++)
                        {
                            sql += lascolumnas[j] + " " + lostipos[j] + ",";
                        }

                        sql = sql.Substring(0, (sql.Length - 1)) + ")";

                        //Response.Write("<br/><br/>" + sql + "<br/><br/>");

                        sqlCmd1 = new SqlCommand(sql, cnx);
                        sqlCmd1.ExecuteNonQuery();
                        sqlCmd1.Dispose();
                        sqlCmd1 = null;

                        Response.Write("leyendo tabla: " + dt1.Rows[i][3].ToString().Trim() + " desde kisam <br/>");

                        sqlCmd2 = new OdbcCommand("select " + dt1.Rows[i][4].ToString().Trim() + " from " + dt1.Rows[i][3].ToString().Trim(), conn);
                        sqlDa2 = new OdbcDataAdapter(sqlCmd2);
                        dt2 = new DataTable();
                        sqlDa2.Fill(dt2);
                        sqlCmd2.Dispose();
                        sqlCmd2 = null;
                        sqlDa2.Dispose();
                        sqlDa2 = null;
                        k = 0;

                        foreach (DataRow fila in dt2.Rows)
                        {
                            sql = "insert into " + dt1.Rows[i][3].ToString().Trim() + " values(";
                            valores = "";
                            l = 0;

                            foreach (var columna in fila.ItemArray)
                            {
                                cad = columna.ToString().Trim();
                                if (cad.IndexOf("'") >= 0) cad = cad.Replace("'", "''");

                                if (lostipos[l] == "int") valores += cad + ",";
                                else if (lostipos[l] == "bigint") valores += cad + ",";
                                else if (lostipos[l].IndexOf("varchar") >= 0) valores += "'" + cad + "',";
                                l++;
                            }

                            valores = valores.Substring(0, (valores.Length - 1));
                            sql += valores + ")";
                            Response.Write("insertando fila: " + k + " en sqlserver <br/>");

                            Response.Write("<br/><br/>" + sql + "<br/><br/>");

                            sqlCmd1 = new SqlCommand(sql, cnx);
                            sqlCmd1.ExecuteNonQuery();
                            sqlCmd1.Dispose();
                            sqlCmd1 = null;
                            k++;
                        }
                    }
                } // end loop tablas

                cnx.Close();
                cnx = null;

                conn.Close();
                conn.Dispose();
                conn = null;
                //////////////////////////////////////////////////

        //
                int i,j,k,l;
                string[] lascolumnas,lostipos;

                cns = "Data Source=VWCORPER2012\\ERSQL2017; Initial Catalog = autoline_mb_gonza; User ID = dukard_db; Password = ansinas8;";
                cnx = new SqlConnection(cns);
                cnx.Open();                
                Response.Write("sqlserver autoline_mb_gonza,  conexion status= " + (cnx.State == ConnectionState.Open).ToString() + "<br/><br/>");

                conn = new OdbcConnection();
                conn.ConnectionString = "DSN=C1Mbenz;Uid=10PORVAZ;Pwd=Cdkmex123;DRIVER=KISAM ODBC driver;SERVER=192.168.11.61,790;DBNAME=CarOne;";
                conn.Open();
                Response.Write("base de datos kisam gonzalitos,  conexion status= " + (conn.State == ConnectionState.Open).ToString() + "<br/><br/>");
                Response.Write("leyendo tabla: struc_tabla <br/><br/><br/>");                
                
                // dt1==>tablas
                sql = "select * from struc_tabla order by indice";
                sqlCmd1 = new SqlCommand(sql, cnx);
                sqlDa1 = new SqlDataAdapter(sqlCmd1);
                dt1 = new DataTable();
                sqlDa1.Fill(dt1);
                sqlCmd1.Dispose();
                sqlCmd1 = null;
                sqlDa1.Dispose();
                sqlDa1 = null;

                // loop para tablas
                for (i = 0; i < dt1.Rows.Count; i++)
                {
                    Response.Write("<br/><br/><br/> borrando tabla: " + dt1.Rows[i][3].ToString().Trim() + " en sqlserver <br/>");
                    sql = "IF OBJECT_ID('" + dt1.Rows[i][3].ToString().Trim() +"', 'U') IS NOT NULL DROP TABLE " + dt1.Rows[i][3].ToString().Trim();
                    sqlCmd1 = new SqlCommand(sql, cnx);
                    sqlCmd1.ExecuteNonQuery();                   
                    sqlCmd1.Dispose();
                    sqlCmd1 = null;
                    lascolumnas = Regex.Split(dt1.Rows[i][4].ToString().Trim(), ",");
                    lostipos = Regex.Split(dt1.Rows[i][5].ToString().Trim(), ",");
                    Response.Write("creando tabla: " + dt1.Rows[i][3].ToString().Trim() + " en sqlserver <br/>");
                    sql = "create table " + dt1.Rows[i][3].ToString().Trim() + " (";                      

                    for (j = 0; j<lascolumnas.Length; j++)
                    {
                        sql += lascolumnas[j] + " " + lostipos[j] + ",";
                    }

                    sql = sql.Substring(0, (sql.Length-1)) + ")";
                    
                    //Response.Write("<br/><br/>" + sql + "<br/><br/>");

                    sqlCmd1 = new SqlCommand(sql, cnx);
                    sqlCmd1.ExecuteNonQuery();
                    sqlCmd1.Dispose();
                    sqlCmd1 = null;

                    Response.Write("leyendo tabla: " + dt1.Rows[i][3].ToString().Trim() + " desde kisam <br/>");

                    sqlCmd2 = new OdbcCommand("select " + dt1.Rows[i][4].ToString().Trim() + " from " + dt1.Rows[i][3].ToString().Trim(), conn);
                    sqlDa2 = new OdbcDataAdapter(sqlCmd2);
                    dt2 = new DataTable();
                    sqlDa2.Fill(dt2);                    
                    sqlCmd2.Dispose();
                    sqlCmd2 = null;
                    sqlDa2.Dispose();
                    sqlDa2 = null;
                    k = 0;

                    foreach (DataRow fila in dt2.Rows)
                    {
                        sql = "insert into " + dt1.Rows[i][3].ToString().Trim() + " values(";
                        valores = "";
                        l = 0;

                        foreach (var columna in fila.ItemArray)
                        {
                            cad = columna.ToString().Trim();
                            if (cad.IndexOf("'") >= 0) cad = cad.Replace("'", "''");

                            if (lostipos[l] == "int") valores += cad + ",";
                            else if (lostipos[l] == "bigint") valores += cad + ",";
                            else if (lostipos[l].IndexOf("varchar") >= 0) valores += "'" + cad + "',";
                            l++;
                        }

                        valores = valores.Substring(0, (valores.Length - 1));
                        sql += valores + ")";
                        Response.Write("insertando fila: " + k + " en sqlserver <br/>");

                        Response.Write("<br/><br/>" + sql + "<br/><br/>");
                        
                        sqlCmd1 = new SqlCommand(sql, cnx);
                        sqlCmd1.ExecuteNonQuery();
                        sqlCmd1.Dispose();
                        sqlCmd1 = null;
                        k++;
                    }



                }

                cnx.Close();
                cnx = null;

                conn.Close();
                conn.Dispose();
                conn = null;

                //

                //gv.DataSource = dt2;
                //dt2.Dispose();
                //dt2 = null;
                //gv.DataBind();
                

        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.DataItemIndex > -1)
                {

                    int i;
                    Panel div;

                    for (i=0;i<e.Row.Cells.Count;i++)
                    {
                        div = new Panel();
                        div.Controls.Add(new LiteralControl(codificar(e.Row.Cells[i].Text.Trim())));
                        e.Row.Cells[i].Text = "";
                        e.Row.Cells[i].Controls.Add(div);
                        div = null;
                    }


                    if (e.Row.DataItemIndex == 0)
                    {
                        gv.HeaderRow.Cells[0].Text = "Id";
                        gv.HeaderRow.Cells[0].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[1].Text = "Evento";
                        gv.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[2].Text = "Asunto";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                    }

                    Panel div = new Panel();
                    String ids = e.Row.Cells[0].Text.ToString();
                    div.ID = "nek0_" + ids;
                    div.Controls.Add(new LiteralControl(ids));
                    e.Row.Cells[0].Text = "";
                    e.Row.Cells[0].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek1_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[1].Text.Trim()));
                    e.Row.Cells[1].Text = "";
                    e.Row.Cells[1].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek2_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[2].Text.Trim()));
                    e.Row.Cells[2].Text = "";
                    e.Row.Cells[2].Controls.Add(div);
                    div = null;
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

         private string codificar(string cadena)
        {
            byte[] bytes = Encoding.Default.GetBytes(cadena);
            //return Encoding.UTF8.GetString(bytes);
            return UnicodeEncoding.UTF8.GetString(bytes);
        }

        *****************************************/





    }
}