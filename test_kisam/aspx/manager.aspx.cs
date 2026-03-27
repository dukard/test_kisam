using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Text.RegularExpressions;

namespace test_kisam.aspx
{
    public partial class manager : System.Web.UI.Page
    {
        string cns, sql, valores, cad,ERROR;
        private SqlConnection cnx;
        public DataTable dt;

        SqlCommand sqlCmd;
        SqlDataAdapter sqlDa;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                //cns = "Data Source=localhost;Initial Catalog=autoline_mb_gonza; Integrated Security=True";
                cns = "Data Source=VWCORPER2012\\ERSQL2017; Initial Catalog = autoline_mb_gonza; User ID = dukard_db; Password = ansinas8";

                if (Page.IsPostBack)
                {
                    try
                    {
                        if (cmd.Value == "nuevo") nuevo();
                        if (cmd.Value == "editar") editar();
                        if (cmd.Value == "borrar") borrar();
                        if (!laberror.Visible)
                        {
                            cmd.Value = "";
                        }
                    }
                    catch (Exception er)
                    {
                        Response.Write(er.ToString());
                    }
                }

                llena_datos();                
            }
            catch (Exception ex)
            {
                Response.Write(ex.ToString());
            }            
        }

        protected void llena_datos()
        {
            dt = new DataTable();
            if (select_sql(cns, "select * from struc_tabla order by agencia,indice"))
            {
                gv.DataSource = dt;
                dt.Dispose();
                gv.DataBind();
            }
            else
            {
                if (ERROR == "Sin Datos")
                {
                    pan4.Visible = false;
                    if (press.Value != "ok") Response.Write("<br/><br/><br/><center><input id='boton' type='button' value='Nuevo' onclick='nuevo();' /></center>");
                }
            }

            ddl1.Items.Add("GONZALITOS");
            ddl1.Items.Add("VALLE");
        }

        protected void nuevo()
        {
            
            laberror.Visible = false;

            try
            {
                pan4.Visible = true;

                if (ejecuta_sql("insert into struc_tabla values('" + ddl1.Text + "'," + t1.Text.Trim() + ",'" + t2.Text.Trim() + "','','')"))
                {
                    cmd.Value = "";
                }
            }
            catch (Exception er)
            {
                laberror.Text = er.ToString();
                laberror.Visible = true;
                return;
            }
        }

        protected void editar()
        {
            /*laberror.Visible = false;

            try
            {
                pan3.Visible = true;

                if (!dato("update", "", "marca='" + hmarca.Value + "',agencia='" + hagencia.Value + "',rs1='" + trs1.Text.Trim() + "',rs2='" + trs2.Text.Trim() + "',rs3='" + trs3.Text.Trim() + "',rs4='" + trs4.Text.Trim() + "',rs5='" + trs5.Text.Trim() + "',rs6='" + trs6.Text.Trim() + "',rs7='" + trs7.Text.Trim() + "',rs8='" + trs8.Text.Trim() + "'", "catalogo3", "id=" + ids.Value))
                {
                    cmd.Value = "";
                }
            }
            catch (Exception er)
            {
                laberror.Text = er.ToString();
                laberror.Visible = true;
                return;
            }*/
        }

        protected void borrar()
        {
            laberror.Visible = false;

            try
            {
                pan4.Visible = true;

                if (ejecuta_sql("delete from struc_tabla where id=" + ids.Value))
                {
                    cmd.Value = "";
                }
            }
            catch (Exception er)
            {
                laberror.Text = er.ToString();
                laberror.Visible = true;
                return;
            }
        }

        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.DataItemIndex > -1)
                {
                    if (e.Row.DataItemIndex == 0)
                    {
                        gv.HeaderRow.Cells[0].Text = "Id";
                        gv.HeaderRow.Cells[0].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[1].Text = "Agencia";
                        gv.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[2].Text = "Indice";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[3].Text = "Nombre Tabla";
                        gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[4].Text = "Campos";
                        gv.HeaderRow.Cells[4].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[5].Text = "Tipos";
                        gv.HeaderRow.Cells[5].HorizontalAlign = HorizontalAlign.Left;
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


                    div = new Panel();
                    div.ID = "nek3_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[3].Text.Trim()));
                    e.Row.Cells[3].Text = "";
                    e.Row.Cells[3].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek4_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[4].Text.Trim()));
                    e.Row.Cells[4].Text = "";
                    e.Row.Cells[4].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek5_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[5].Text.Trim()));
                    e.Row.Cells[5].Text = "";
                    e.Row.Cells[5].Controls.Add(div);
                    div = null;
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        private bool select_sql(string conn_string, string sql_inst)
        {
            try
            {
                ERROR = "";
                cnx = new SqlConnection(conn_string);
                cnx.Open();
                sqlCmd = new SqlCommand(sql_inst, cnx);
                sqlDa = new SqlDataAdapter(sqlCmd);
                sqlDa.Fill(dt);
                cnx.Close();
                cnx.Dispose();
                cnx = null;
                sqlCmd.Dispose();
                sqlCmd = null;
                sqlDa.Dispose();
                sqlDa = null;

                if (dt.Rows.Count < 1)
                {
                    ERROR = "Sin Datos";
                    return false;
                }
                else return true;
            }
            catch (Exception ex)
            {
                Response.Write(ex.ToString());
                return false;
            }
        }

        private bool ejecuta_sql(string instruccion)
        {
            try
            {
                cnx = new SqlConnection(cns);
                cnx.Open();
                sqlCmd = new SqlCommand(instruccion, cnx);
                sqlCmd.ExecuteNonQuery();
                cnx.Close();
                cnx = null;
                sqlCmd.Dispose();
                sqlCmd = null;
                return true;
            }
            catch (Exception ex)
            {
                Response.Write(ex.ToString());
                return false;
            }
        }









    }
}