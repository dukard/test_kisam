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
    public partial class alta_campos : System.Web.UI.Page
    {
        string cns, sql, valores, cad, ERROR;
        private SqlConnection cnx;
        public DataTable dt;

        SqlCommand sqlCmd;
        SqlDataAdapter sqlDa;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                if (cmd.Value == "grabar")
                {
                    try
                    {
                        //cns = "Data Source=localhost;Initial Catalog=autoline_mb_gonza; Integrated Security=True";
                        cns = "Data Source=VWCORPER2012\\ERSQL2017; Initial Catalog = autoline_mb_gonza; User ID = dukard_db; Password = ansinas8";

                        if (ejecuta_sql("update struc_tabla set agencia='" + ddl1.Text + "',indice=" + t1.Text.Trim() + ",nombretabla='" + t2.Text.Trim() + "',nombrescolumnas='" + hcampos.Value + "',tiposcolumnas='" + htipos.Value + "' where id=" + hids.Value))
                        {
                            todo.Visible = false;
                            Response.Write("<br/><br/><br/><center>Registro Editado</center>");
                        }
                        else
                        {
                            todo.Visible = false;
                            Response.Write(ERROR);
                        }
                    }
                    catch (Exception ex)
                    {
                        todo.Visible = false;
                        Response.Write(ex.ToString());
                    }
                }
            }
            else
            {
                //Response.Write(Request.QueryString["ids"] + "  " + Request.QueryString["agencia"] + "  " + Request.QueryString["indice"] + "  " + Request.QueryString["nombre"] + "  " + Request.QueryString["campos"] + "  " + Request.QueryString["tipos"]);
                hids.Value = Request.QueryString["ids"];
                hagencia.Value = Request.QueryString["agencia"];
                hindice.Value = Request.QueryString["indice"];
                hnombre.Value= Request.QueryString["nombre"];
                hcampos.Value = Request.QueryString["campos"];
                htipos.Value = Request.QueryString["tipos"];
                cmd.Value = "nuevo";
            }

            ddl1.Items.Add("GONZALITOS");
            ddl1.Items.Add("VALLE");
            ddl1.Text = hagencia.Value;
            t1.Text = hindice.Value;
            t2.Text = hnombre.Value;
            t10.Text = "";
            t20.Text = "";
            llena_grid();
        }

        protected void llena_grid()
        {
            int i;
            string[] campos, tipos;
            string cad1="",cad2="";
            DataRow fila;

            if (cmd.Value == "nuevo")
            {
                if (hcampos.Value.Trim() != "")
                {
                    campos = Regex.Split(hcampos.Value, "\\,");
                    tipos = Regex.Split(htipos.Value, "\\,");
                    dt = new DataTable();
                    dt.Columns.Add("Campo");
                    dt.Columns.Add("Tipo");

                    for (i = 0; i < campos.Length; i++)
                    {
                        fila = dt.NewRow();
                        fila[0] = campos[i];
                        fila[1] = tipos[i];
                        dt.Rows.Add(fila);
                    }

                    gv.DataSource = dt;
                    gv.DataBind();
                }
            }
            else if (cmd.Value == "editar")
            {
                campos = Regex.Split(hcampos.Value, "\\,");
                tipos = Regex.Split(htipos.Value, "\\,");

                for (i = 0; i < campos.Length; i++)
                {
                    if((campos[i]==rcampos.Value.Trim())&&(tipos[i]==rtipos.Value.Trim()))
                    {
                        campos[i] = ecampos.Value.Trim();
                        tipos[i] = etipos.Value.Trim();
                        break;
                    }
                }

                for (i = 0; i < campos.Length; i++)
                {
                    cad1 += campos[i] + ",";
                    cad2 += tipos[i] + ",";
                }

                if ((cad1 != "") && (cad2 != ""))
                {
                    cad1 = cad1.Substring(0, (cad1.Length - 1));
                    cad2 = cad2.Substring(0, (cad2.Length - 1));
                    hcampos.Value = cad1;
                    htipos.Value = cad2;
                }

                dt = new DataTable();
                dt.Columns.Add("Campo");
                dt.Columns.Add("Tipo");

                for (i = 0; i < campos.Length; i++)
                {
                    fila = dt.NewRow();
                    fila[0] = campos[i];
                    fila[1] = tipos[i];
                    dt.Rows.Add(fila);
                }

                gv.DataSource = dt;
                gv.DataBind();
            }
            else if (cmd.Value == "borrar")
            {
                campos = Regex.Split(hcampos.Value, "\\,");
                tipos = Regex.Split(htipos.Value, "\\,");

                for (i = 0; i < campos.Length; i++)
                {
                    if ((campos[i] == rcampos.Value.Trim()) && (tipos[i] == rtipos.Value.Trim()))
                    {
                        //
                    }
                    else
                    {
                        cad1 += campos[i] + ",";
                        cad2 += tipos[i] + ",";
                    }
                }

                if ((cad1 != "") && (cad2 != ""))
                {
                    cad1 = cad1.Substring(0, (cad1.Length - 1));
                    cad2 = cad2.Substring(0, (cad2.Length - 1));
                    hcampos.Value = cad1;
                    htipos.Value = cad2;

                    campos = Regex.Split(hcampos.Value, "\\,");
                    tipos = Regex.Split(htipos.Value, "\\,");
                    dt = new DataTable();
                    dt.Columns.Add("Campo");
                    dt.Columns.Add("Tipo");

                    for (i = 0; i < campos.Length; i++)
                    {
                        fila = dt.NewRow();
                        fila[0] = campos[i];
                        fila[1] = tipos[i];
                        dt.Rows.Add(fila);
                    }

                    gv.DataSource = dt;
                    gv.DataBind();
                }
            }

            //cad = "<br/><br/><br/><center><input id='boton' type='button' value='Agregar Campo' onclick='nuevo();' /></center>";
            //pan1.Controls.Add(new LiteralControl(cad));
        }

        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.DataItemIndex > -1)
                {
                    if (e.Row.DataItemIndex == 0)
                    {
                        gv.HeaderRow.Cells[0].Text = "";
                        gv.HeaderRow.Cells[0].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[1].Text = "";
                        gv.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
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
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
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