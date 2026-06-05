using System;
using System.Data;
using System.Data.SqlClient;

namespace CRUD_INDIVIDUAL_6376115
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=DAN\SQLEXPRESS2025;Initial Catalog=TOTAL_SUELDO;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        private void Mensaje(string texto)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "msg" + Guid.NewGuid(),
                "alert('" + texto + "');", true);
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtEmpleado.Text) ||
                string.IsNullOrWhiteSpace(txtPagoHora.Text))
            {
                Mensaje("Complete las horas trabajadas por día y el pago por hora.");
                return false;
            }

            if (!double.TryParse(txtPagoHora.Text.Trim(), out _))
            {
                Mensaje("El Pago por hora debe ser un número.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTotalHoras.Text) ||
                string.IsNullOrWhiteSpace(txtSueldoTotal.Text))
            {
                Mensaje("Primero presione Calcular para obtener el Total de horas y el Sueldo.");
                return false;
            }

            return true;
        }

        private bool ValidarId()
        {
            if (string.IsNullOrWhiteSpace(txtIdEmpleado.Text))
            {
                Mensaje("Ingrese el Id del empleado.");
                return false;
            }
            if (!int.TryParse(txtIdEmpleado.Text.Trim(), out _))
            {
                Mensaje("El Id del empleado debe ser un número.");
                return false;
            }
            return true;
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            txtIdEmpleado.Text = "";
            txtEmpleado.Text = "";
            txtLunes.Text = ""; txtMartes.Text = ""; txtMiercoles.Text = "";
            txtJueves.Text = ""; txtViernes.Text = ""; txtSabado.Text = "";
            txtPagoHora.Text = ""; txtTotalHoras.Text = ""; txtSueldoTotal.Text = "";
            txtIdEmpleado.Focus();
        }

        protected void btnCalcular_Click(object sender, EventArgs e)
        {
            double lunes, martes, miercoles, jueves, viernes, sabado, pagoHora;

            if (!double.TryParse(txtLunes.Text, out lunes) ||
                !double.TryParse(txtMartes.Text, out martes) ||
                !double.TryParse(txtMiercoles.Text, out miercoles) ||
                !double.TryParse(txtJueves.Text, out jueves) ||
                !double.TryParse(txtViernes.Text, out viernes) ||
                !double.TryParse(txtSabado.Text, out sabado) ||
                !double.TryParse(txtPagoHora.Text, out pagoHora))
            {
                Mensaje("Ingrese solo números válidos en las horas y el pago por hora.");
                return;
            }

            double sumaHoras = lunes + martes + miercoles + jueves + viernes + sabado;
            double sueldo = sumaHoras * pagoHora;

            txtTotalHoras.Text = sumaHoras.ToString();
            txtSueldoTotal.Text = sueldo.ToString();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                string query = "insert into Sueldos (NombreEmpleado, Lunes, Martes, Miercoles, Jueves, Viernes, Sabado, HorasSemanales, PagoPorHora, SueldoTotal) " +
                               "values ('" + txtEmpleado.Text + "', " + txtLunes.Text + ", " + txtMartes.Text + ", " + txtMiercoles.Text + ", " +
                               txtJueves.Text + ", " + txtViernes.Text + ", " + txtSabado.Text + ", " + txtTotalHoras.Text + ", " + txtPagoHora.Text + ", " + txtSueldoTotal.Text + ")";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                Mensaje("Sueldo guardado con éxito.");
            }
            catch (Exception ex)
            {
                Mensaje("Error al guardar: " + ex.Message.Replace("'", " "));
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            if (!ValidarId()) return;
            if (!ValidarCampos()) return;

            try
            {
                string query = "update Sueldos set NombreEmpleado='" + txtEmpleado.Text + "', " +
                               "Lunes=" + txtLunes.Text + ", Martes=" + txtMartes.Text + ", Miercoles=" + txtMiercoles.Text + ", " +
                               "Jueves=" + txtJueves.Text + ", Viernes=" + txtViernes.Text + ", Sabado=" + txtSabado.Text + ", " +
                               "HorasSemanales=" + txtTotalHoras.Text + ", PagoPorHora=" + txtPagoHora.Text + ", SueldoTotal=" + txtSueldoTotal.Text + " " +
                               "where IdEmpleado=" + txtIdEmpleado.Text.Trim();

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                Mensaje("Registro actualizado.");
            }
            catch (Exception ex)
            {
                Mensaje("Error al actualizar: " + ex.Message.Replace("'", " "));
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!ValidarId()) return;

            bool encontrado = false;
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("select * from Sueldos where IdEmpleado=" + txtIdEmpleado.Text.Trim(), con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtEmpleado.Text = dr["NombreEmpleado"].ToString();
                    txtLunes.Text = dr["Lunes"].ToString();
                    txtMartes.Text = dr["Martes"].ToString();
                    txtMiercoles.Text = dr["Miercoles"].ToString();
                    txtJueves.Text = dr["Jueves"].ToString();
                    txtViernes.Text = dr["Viernes"].ToString();
                    txtSabado.Text = dr["Sabado"].ToString();

                    txtTotalHoras.Text = dr["HorasSemanales"].ToString();
                    txtPagoHora.Text = dr["PagoPorHora"].ToString();
                    txtSueldoTotal.Text = dr["SueldoTotal"].ToString();
                    encontrado = true;
                }
                if (!encontrado) Mensaje("Registro no encontrado.");
            }
            catch (Exception ex)
            {
                Mensaje("Error al buscar: " + ex.Message.Replace("'", " "));
            }
            finally
            {
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!ValidarId()) return;

            try
            {
                SqlDataAdapter da = new SqlDataAdapter("delete from Sueldos where IdEmpleado=" + txtIdEmpleado.Text.Trim(), con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                Mensaje("Registro eliminado.");
            }
            catch (Exception ex)
            {
                Mensaje("Error al eliminar: " + ex.Message.Replace("'", " "));
            }
        }

        protected void btnMostrar_Click(object sender, EventArgs e)
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("select * from Sueldos", con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                GridViewSueldos.DataSource = ds.Tables[0];
                GridViewSueldos.DataBind();
            }
            catch (Exception ex)
            {
                Mensaje("Error al mostrar: " + ex.Message.Replace("'", " "));
            }
        }
    }
}