<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="CRUD_INDIVIDUAL_6376115.WebForm1" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Sueldo por Horas Trabajadas</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style type="text/css">
        /* Botones rosa pastel */
        .btn-rosa {
            background-color: #f8c8dc;
            border-color: #f3b0cd;
            color: #6d2c4f;
        }
        .btn-rosa:hover {
            background-color: #f3b0cd;
            border-color: #eda0c2;
            color: #5a1f40;
        }
    </style>
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <div class="container my-4" style="max-width: 750px;">

            <h1 class="text-center fw-bold mb-4">SUELDO POR HORAS TRABAJADAS</h1>

            <div class="card shadow-sm mb-4">
                <div class="card-body">

                    <div class="row mb-3">
                        <label class="col-sm-4 col-form-label fw-semibold">Id Empleado</label>
                        <div class="col-sm-8">
                            <div class="input-group">
                                <asp:TextBox ID="txtIdEmpleado" runat="server" CssClass="form-control"></asp:TextBox>
                                <asp:Button ID="btnCalcular" runat="server" Text="Calcular" CssClass="btn btn-rosa" OnClick="btnCalcular_Click" />
                            </div>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-sm-4 col-form-label fw-semibold">Empleado</label>
                        <div class="col-sm-8">
                            <asp:TextBox ID="txtEmpleado" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-sm-4 col-form-label fw-semibold">Lunes</label>
                        <div class="col-sm-8">
                            <asp:TextBox ID="txtLunes" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-sm-4 col-form-label fw-semibold">Martes</label>
                        <div class="col-sm-8">
                            <asp:TextBox ID="txtMartes" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-sm-4 col-form-label fw-semibold">Miercoles</label>
                        <div class="col-sm-8">
                            <asp:TextBox ID="txtMiercoles" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-sm-4 col-form-label fw-semibold">Jueves</label>
                        <div class="col-sm-8">
                            <asp:TextBox ID="txtJueves" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-sm-4 col-form-label fw-semibold">Viernes</label>
                        <div class="col-sm-8">
                            <asp:TextBox ID="txtViernes" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-sm-4 col-form-label fw-semibold">Sabado</label>
                        <div class="col-sm-8">
                            <asp:TextBox ID="txtSabado" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-sm-4 col-form-label fw-semibold">Pago por hora</label>
                        <div class="col-sm-8">
                            <asp:TextBox ID="txtPagoHora" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <label class="col-sm-4 col-form-label fw-semibold">Total de horas</label>
                        <div class="col-sm-8">
                            <asp:TextBox ID="txtTotalHoras" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row mb-0">
                        <label class="col-sm-4 col-form-label fw-semibold">Sueldo Total</label>
                        <div class="col-sm-8">
                            <asp:TextBox ID="txtSueldoTotal" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>

                </div>
            </div>

            <div class="d-flex flex-wrap gap-2 justify-content-center mb-4">
                <asp:Button ID="btnNuevo" runat="server" CssClass="btn btn-rosa" Text="Nuevo" OnClick="btnNuevo_Click" />
                <asp:Button ID="btnGuardar" runat="server" CssClass="btn btn-rosa" Text="Guardar" OnClick="btnGuardar_Click" />
                <asp:Button ID="btnActualizar" runat="server" CssClass="btn btn-rosa" Text="Actualizar" OnClick="btnActualizar_Click" />
                <asp:Button ID="btnEliminar" runat="server" CssClass="btn btn-rosa" Text="Eliminar" OnClick="btnEliminar_Click"
                    OnClientClick="return confirm('¿Está seguro de eliminar este registro?');" />
                <asp:Button ID="btnMostrar" runat="server" CssClass="btn btn-rosa" Text="Mostrar" OnClick="btnMostrar_Click" />
                <asp:Button ID="btnBuscar" runat="server" CssClass="btn btn-rosa" Text="Buscar" OnClick="btnBuscar_Click" />
            </div>

            <div class="table-responsive mb-4">
                <asp:GridView ID="GridViewSueldos" runat="server" CssClass="table table-striped table-bordered table-hover align-middle" GridLines="None">
                    <HeaderStyle CssClass="table-primary" />
                </asp:GridView>
            </div>

        </div>
    </form>
</body>
</html>