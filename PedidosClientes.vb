Imports MediaFoundation

Partial Friend Class PedidosClientes
#Region "Propiedades"
    Private WithEvents MnuSuperior As New MnuSuperior()
    Private cod As String = ""
    Private sql As String = ""
    Private cad As String = ""
    Private basu1 As String = "", basu2 As String = ""
    Private ds As New DataSet
    Private Const OpPrg As Integer = 260
    Private SoloLectura As Boolean

    Private _codigoEnlace As String = ""

    Private SelBookmarks As New List(Of Object)

    Private basuLin As String = ""
    Private basuLinPres As String = ""
    Private basuLinServ As String = ""
    Private basuVenCli As String = ""
    Private basuConsum As String = ""
    Private wB, wA As Double
    Private horaSiguienteDia As Integer
    Private DiasConsumo As Integer
    Private ControlRetorno As Integer
    '-1 --> No vienen de ningún sitio
    '0 --> ListCampo(0) 'Almacén
    '1,2,3,4,5,7,8,9 --> Campo(ControlRetorno)
    '100 --> Lineas
    '101 --> LinPres
    Private IncBusNOAct As Boolean
    Private TabLis(9) As String
    Private CodMod_PedCli As String = ""
    Private Linea_Cargada As Integer
    Private Articulo_Cargado As String = ""
    Private DataGridReturn As Boolean
    Private NoEjecutarLostFocus As Boolean
    Private CliConsum As Integer
    Private SubCliConsum As Integer

    Private vendedorBLQ As String = ""
    Private pedObtIni As Boolean

    Private GridActivo As String = ""
    Private seCierra As Boolean = False

    Private WithEvents lblArticulo As Label
    Private WithEvents lblPedido As Label
    Private actualizandoPosicion As Boolean = False

    Private textChangeTimer As Timer
    Private lastSearchText As String = ""


    '++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    Dim valor_cartera, Valor, valor1, valor_alb As Decimal
    Dim valor_imp, valor_total, valor_cobPte, valor_remesa As Decimal

    Public Property CodigoEnlace As String
        Get
            Return _codigoEnlace
        End Get
        Set(value As String)
            _codigoEnlace = value
        End Set
    End Property
#End Region

    Public Sub New()
        InitializeComponent()
        InicializarMenuSuperior()
    End Sub

    Private Sub PedidosClientes_Load(sender As Object, e As EventArgs) Handles Me.Load
        ' Suspender layout al inicio para evitar parpadeos durante la carga
        Me.SuspendLayout()
        If spGdPed IsNot Nothing Then spGdPed.SuspendLayout()
        If spGdPed.Panel1 IsNot Nothing Then spGdPed.Panel1.SuspendLayout()
        If spGdPed.Panel2 IsNot Nothing Then spGdPed.Panel2.SuspendLayout()

        Try
            PersonalizarControles()
            CargarCombos()
            horaSiguienteDia = Convert.ToInt32(BuscarCampo(nt_ParamEmp, "valor", "codigo = 32", 25))
            If horaSiguienteDia < 0 Or horaSiguienteDia > 24 Then horaSiguienteDia = 6
            DiasConsumo = Convert.ToInt32(BuscarCampo(nt_ParamEmp, "valor", "codigo = 33", -1))
            If DiasConsumo < 0 Or DiasConsumo > 999 Then DiasConsumo = 60
            lblConAcum.Text = $"CONSUMOS ACUMULADOS ({DiasConsumo} últimos días)"
            CrearBasusPedidos()
            ' Actualizar posiciones después de que todo esté cargado
            Me.BeginInvoke(New Action(AddressOf ActualizarPosicionEtiquetas))
        Finally
            ' Reanudar layout al final - en orden inverso
            If spGdPed.Panel2 IsNot Nothing Then spGdPed.Panel2.ResumeLayout(False)
            If spGdPed.Panel1 IsNot Nothing Then spGdPed.Panel1.ResumeLayout(False)
            If spGdPed IsNot Nothing Then spGdPed.ResumeLayout(False)
            Me.ResumeLayout(True) ' True en el último para forzar layout completo
        End Try

    End Sub

    Private Sub BtRegistroSig()
        Throw New NotImplementedException()
    End Sub

    Private Sub BtRegistroAnt()
        Throw New NotImplementedException()
    End Sub

    Private Sub BtUltimoRegistro()
        Throw New NotImplementedException()
    End Sub

    Private Sub BtPrimerRegistro()
        Throw New NotImplementedException()
    End Sub

    Private Sub CerrarFormulario()
        Throw New NotImplementedException()
    End Sub

    Private Sub CancelarEdicion()
        Throw New NotImplementedException()
    End Sub

    Private Sub EliminarPedido()
        Throw New NotImplementedException()
    End Sub

    Private Sub GuardarPedido()
        Throw New NotImplementedException()
    End Sub

    Private Sub NuevoPedido()
        Throw New NotImplementedException()
    End Sub
#Region "Métodos propios"

    Private Sub InicializarMenuSuperior()
        ' Insertar el menú superior y colocarlo arriba
        MnuSuperior.Dock = DockStyle.Top
        MnuSuperior.Name = "MnuSuperior"
        MnuSuperior.BringToFront()
        Me.Controls.Add(MnuSuperior)

        ' Asignar acciones a los botones comunes
        MnuSuperior.Nuevo = AddressOf NuevoPedido
        MnuSuperior.Guardar = AddressOf GuardarPedido
        MnuSuperior.Eliminar = AddressOf EliminarPedido
        MnuSuperior.Cancelar = AddressOf CancelarEdicion
        MnuSuperior.Salir = AddressOf CerrarFormulario

        MnuSuperior.RegPri = AddressOf BtPrimerRegistro
        MnuSuperior.RegUlt = AddressOf BtUltimoRegistro
        MnuSuperior.RegAnt = AddressOf BtRegistroAnt
        MnuSuperior.RegSig = AddressOf BtRegistroSig

        ' (Opcional) Ocultar botones que no se usan en este formulario
        MnuSuperior.Barra.Items("tsImprimir").Visible = True
        MnuSuperior.Barra.Items("tsPdf").Visible = True
        MnuSuperior.Barra.Items("tsControlAct").Visible = True
    End Sub

    Private Sub PersonalizarControles()
        AplicarEstiloGpBox(Me)
        AplicarMargenATodosLosTextBox(Me)
        FormatearDataGridViewSinAS(dgArtServ, New Font("Gadugi", 8, FontStyle.Bold))
        FormatearDataGridViewSinAS(dgConAcum, New Font("Gadugi", 8, FontStyle.Bold))
        FormatearDataGridViewSinAS(dgPedido, New Font("Gadugi", 8, FontStyle.Bold))
        FormatearDataGridViewSinAS(dgPres, New Font("Gadugi", 8, FontStyle.Bold))
        FormatearDataGridViewSinAS(dgUltVenArt, New Font("Gadugi", 8, FontStyle.Bold))
        FormatearDataGridViewSinAS(dgUltVenCli, New Font("Gadugi", 8, FontStyle.Bold))

        ' Inicializar las etiquetas de encabezado después de formatear el grid
        InicializarEtiquetasEncabezado()
    End Sub

    Public Sub AplicarEstiloGpBox(contenedor As Control)

        For Each ctrl As Control In contenedor.Controls

            If TypeOf ctrl Is GroupBox Then
                Dim gb = DirectCast(ctrl, GroupBox)
                ' Limpia ambos handlers para evitar duplicados/cruces...
                RemoveHandler gb.Paint, AddressOf HandlerPaintGroupBox
                ' ...y añade el que toque según estemos o no bajo tabUbic
                AddHandler gb.Paint, AddressOf HandlerPaintGroupBox
            End If
            ' Recorre hijos
            If ctrl.HasChildren Then
                AplicarEstiloGpBox(ctrl)
            End If
        Next
    End Sub

    Public Sub HandlerPaintGroupBox(sender As Object, e As PaintEventArgs)

        Dim gb As GroupBox = DirectCast(sender, GroupBox)

        If gb.Name = "gbLblArt" Then
            DibujarGroupBoxPersonalizado(gb, e, Color.AliceBlue, Color.AliceBlue, 0, 0)
        Else
            DibujarGroupBoxPersonalizado(gb, e, Color.AliceBlue, Color.LightSteelBlue, 1, 6)
        End If
    End Sub

    Private Sub txt_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCli.KeyDown
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Select Case txt.Name
            Case "txtCli"
                Select Case e.KeyCode
                    Case Keys.Return
                        If Not String.IsNullOrWhiteSpace(txt.Text) Then
                            Dim cod As String = txt.Text
                            CargarCliente(cod)
                        End If
                    Case Keys.F2
                        Buscar("txtCli")
                End Select
        End Select
    End Sub

    Private Sub Buscar(ByVal campo As String)
        Dim sql As String = ""
        Dim dia As New dlgFinder()
        Select Case campo
            'Case "txtCod"
            '    sql = $"SELECT codigo, nombre, anotac, pvp1 FROM {nt_Artic}"
            '    dia.Find_SQL = sql
            '    If dia.ShowDialog = DialogResult.OK Then
            '        txtCod.Text = dia.Selected_Row("codigo")
            '        CargarArticulo(txtCod.Text)
            '    End If
            Case "txtCli"
                sql = $"SELECT codigo, nombre, nif, pobfis, telef1 FROM {nt_CliBasic} WHERE activo = 'S'"
                dia.Find_SQL = sql
                If dia.ShowDialog = DialogResult.OK Then
                    txtCli.Text = dia.Selected_Row("codigo")
                    txtDatCli.Text = dia.Selected_Row("nombre")
                End If
                'Case "txtCodArt"
                '    sql = $"SELECT codigo, nombre, anotac, pvp1 FROM {nt_Artic}"
                '    dia.Find_SQL = sql
                '    If dia.ShowDialog = DialogResult.OK Then
                '        txtCodArt.Text = dia.Selected_Row("codigo")
                '        txtNomArt.Text = dia.Selected_Row("nombre")
                '    End If
                'Case "txtArtOr"
                '    sql = $"SELECT codigo, nombre, anotac, pvp1 FROM {nt_Artic}"
                '    dia.Find_SQL = sql
                '    If dia.ShowDialog = DialogResult.OK Then
                '        txtArtOr.Text = dia.Selected_Row("codigo")
                '        lblNomArtOr.Text = dia.Selected_Row("nombre")
                '    End If
                'Case "txtPres"
                '    sql = $"SELECT codigo, nombre FROM {nt_PresProd}"
                '    dia.Find_SQL = sql
                '    If dia.ShowDialog = DialogResult.OK Then
                '        txtPres.Text = dia.Selected_Row("codigo")
                '        lblNomPres.Text = dia.Selected_Row("nombre")
                '    End If
        End Select
    End Sub

    Private Sub CargarCliente(ByVal cod As String)
#Region "Datos cliente"
        CargarDatosCli(cod)
#End Region
    End Sub

    Private Sub CrearBasusPedidos()
        'Creamos las tablas basura que emplearemos para el control de las líneas
        basuLin = nomTBasu & "PedCli_Lin_" & STrim(Me.Handle.ToInt32())
        basuLinPres = nomTBasu & "PedCli_LinPres_" & STrim(Me.Handle.ToInt32())
        basuLinServ = nomTBasu & "PedCli_LinServ_" & STrim(Me.Handle.ToInt32())
        basuVenCli = nomTBasu & "PedCli_VenCli_" & STrim(Me.Handle.ToInt32())
        basuConsum = nomTBasu & "PedCli_Consum_" & STrim(Me.Handle.ToInt32())
        If ExistTabla(basuLin) Then
            Exec_SQL("DROP TABLE " & basuLin)
        End If
        If ExistTabla(basuLinPres) Then
            Exec_SQL("DROP TABLE " & basuLinPres)
        End If
        If ExistTabla(basuLinServ) Then
            Exec_SQL("DROP TABLE " & basuLinServ)
        End If
        If ExistTabla(basuVenCli) Then
            Exec_SQL("DROP TABLE " & basuVenCli)
        End If
        Dim cad As String = "CREATE TABLE " & basuLin & " ("
        cad = cad & "numlin SMALLINT, " '00 --> 00
        cad = cad & "numord SMALLINT, " '01 --> 01
        cad = cad & "codart VARCHAR(13), " '02 --> 02
        cad = cad & "descrip VARCHAR(40), " '03 --> 03
        cad = cad & "cajas INTEGER, " '04 --> 04
        cad = cad & "unidades DECIMAL(19,5), " '05 --> 05
        cad = cad & "kilos DECIMAL(19,5), " '06 --> 06
        cad = cad & "precio DECIMAL(19,5), " '07 --> 07
        cad = cad & "dtound DECIMAL(19,5), " '08 --> 08
        cad = cad & "dtopor DECIMAL(9,2), " '09 --> 09
        cad = cad & "prcneto DECIMAL(19,5), " 'nn --> 10
        cad = cad & "importe MONEY, " '10 --> 11
        cad = cad & "tipiva TINYINT, " '11 --> 12
        cad = cad & "cerrado VARCHAR(1), " '12 --> 13
        cad = cad & "tipprec VARCHAR(1), " '13 --> 14
        cad = cad & "observac VARCHAR(1000), " '14 --> 15
        cad = cad & "undcaj DECIMAL(19,5), " '15 --> 16
        cad = cad & "kilcaj DECIMAL(19,5), " '16 --> 17
        cad = cad & "kilund DECIMAL(19,5), " '17 --> 18
        cad = cad & "impesp DECIMAL(19,5), " '18 --> 19
        cad = cad & "tipalm VARCHAR(5), " '19 --> 20
        cad = cad & "campo_c VARCHAR(1), " '20 --> 21
        cad = cad & "campo_u VARCHAR(1), " '21 --> 22
        cad = cad & "campo_k VARCHAR(1), " '22 --> 23
        cad = cad & "lote_tr VARCHAR(20), " '23 --> 24
        cad = cad & "fchcad_tr DATETIME, " '24 --> 25
        cad = cad & "codtraz_tr VARCHAR(14))" '25 --> 26
        Exec_SQL(cad)

        Dim nLin As Integer = Convert.ToInt32(BuscarCampo(nt_ParamEmp, "valor", "codigo = 37", 0))
        If nLin <= 0 Then nLin = 100 Else If nLin > 999 Then nLin = 100
        cad = "CREATE TABLE " & basuLinPres & " ("
        cad = cad & "numlin1 SMALLINT, "
        cad = cad & "numlin2 SMALLINT, "
        cad = cad & "codartorig VARCHAR(13), "
        cad = cad & "nomartorig VARCHAR(40), "
        cad = cad & "presprod VARCHAR(3), "
        cad = cad & "nompresprod VARCHAR(30), "
        cad = cad & "sala VARCHAR(3), "
        cad = cad & "nomsala VARCHAR(30), "
        cad = cad & "observac VARCHAR(100))"
        Exec_SQL(cad)

        cad = "CREATE TABLE " & basuLinServ & " ("
        cad = cad & "numlin1 SMALLINT, "
        cad = cad & "numlin2 SMALLINT, "
        cad = cad & "cajas INTEGER, "
        cad = cad & "unidades DECIMAL(19,5), "
        cad = cad & "kilos DECIMAL(19,5), "
        cad = cad & "fecha DATETIME, "
        cad = cad & "codfac VARCHAR(13), "
        cad = cad & "codalb VARCHAR(14), "
        cad = cad & "nlalb SMALLINT)"
        Exec_SQL(cad)

        cad = "CREATE TABLE " & basuVenCli & " ("
        cad = cad & "fecha DATETIME, "
        cad = cad & "dto1 DECIMAL(9,2), "
        cad = cad & "dto2 DECIMAL(9,2), "
        cad = cad & "dto3 DECIMAL(9,2), "
        cad = cad & "numlin SMALLINT, "
        cad = cad & "numord SMALLINT, "
        cad = cad & "codart VARCHAR(13), "
        cad = cad & "descrip VARCHAR(40), "
        cad = cad & "cajas INTEGER, "
        cad = cad & "unidades DECIMAL(19,5), "
        cad = cad & "kilos DECIMAL(19,5), "
        cad = cad & "precio DECIMAL(19,5), "
        cad = cad & "dtound DECIMAL(19,5), "
        cad = cad & "dtopor DECIMAL(9,2), "
        cad = cad & "importe MONEY, "
        cad = cad & "tipprec VARCHAR(1), "
        cad = cad & "prneto DECIMAL(19,5), "
        cad = cad & "lote VARCHAR(20), "
        cad = cad & "fchcad DATETIME, "
        cad = cad & "codfac VARCHAR(13), "
        cad = cad & "codalb VARCHAR(14))"
        Exec_SQL(cad)

        cad = "CREATE TABLE " & basuConsum & " ("
        cad = cad & "codart VARCHAR(13), "
        cad = cad & "descrip VARCHAR(40), "
        cad = cad & "cajas INTEGER, "
        cad = cad & "unidades DECIMAL(19,5), "
        cad = cad & "kilos DECIMAL(19,5), "
        cad = cad & "prmedio DECIMAL(19,5), "
        cad = cad & "importe MONEY, "
        cad = cad & "tipprec VARCHAR(1))"
        Exec_SQL(cad)
    End Sub

    Private Sub CargarCombos()
        Dim dicCombos As New Dictionary(Of ComboBox, String) From {
            {cbRep, nt_Emp},
            {cbForEnv, nt_ForEnv},
            {cbnotAvis, nt_NotAvis},
            {cbAlm, nt_Almac},
            {cbRuta, nt_Rut},
            {cbTransp, nt_Trans},
            {cbSubCli, nt_CliSub},
            {cbVend, nt_Emp}}

        For Each kvp In dicCombos
            Dim cmb As ComboBox = kvp.Key
            Dim tabla As String = kvp.Value

            Select Case cmb.Name
                Case "cbSubCli"
                    If Not String.IsNullOrWhiteSpace(txtCli.Text) Then
                        If BuscarCampo(nt_CliSub, "subcli", $"codigo = {CadSql(txtCli.Text)}", 0) = 0 Then
                            Continue For
                        Else
                            sql = $"SELECT dbo.FormatoNumero(subcli,0,0,1)+' - '+nombre AS nom, subcli AS codigo 
                                    FROM {kvp.Value}
                                    WHERE codigo = {CadSql(txtCli.Text)}
                                    AND activo = 'S' ORDER BY codigo"
                        End If
                    End If
                Case Else
                    sql = $"SELECT dbo.FormatoNumero(codigo,0,0,1) + ' - ' + UPPER(nombre) AS nom, codigo FROM {kvp.Value} ORDER BY codigo"
            End Select

            Select_Data(sql, cmb.Name, ds)

            With cmb
                .DataSource = ds.Tables(cmb.Name)
                .DisplayMember = "nom"
                .ValueMember = "codigo"
                .SelectedIndex = -1
            End With
        Next

        Dim alm As Integer
        alm = BuscarCampo(nt_OrdEsp, "codigo", $"almacen = {CodPT}", 0)
        If alm < 0 OrElse alm > 9 OrElse Not ExisteRegistro(nt_Almac, "codigo", TipoCampos.tcNUM, alm) Then
            alm = 0
        End If
        cbAlm.SelectedValue = alm
    End Sub

    Private Sub CargarDatosCli(ByVal cod As String)
        Dim c1 As String = ""
        Dim tc As Integer
        sql = $"SELECT * FROM {nt_CliBasic} WHERE codigo = {CadSql(cod)}"
        Select_Data(sql, "DatCli", ds)
        If ds.Tables("DatCli").Rows.Count() > 0 Then
            Dim fila As DataRow = ds.Tables("DatCli").Rows(0)
            If Not IsDBNull(fila("NomCom")) Then ponTXT(c1, fila("NomCom").ToString())
            If Not IsDBNull(fila("telef1")) Then ponTXT(c1, fila("telef1").ToString())
            If Not IsDBNull(fila("telef2")) Then ponTXT(c1, fila("telef2").ToString())
            If Not IsDBNull(fila("fax")) Then
                If fila("fax").Trim() <> "" Then ponTXT(c1, "Fax: " & fila("fax").ToString().Trim())
            End If
            If Not IsDBNull(fila("movil")) Then ponTXT(c1, fila("movil").ToString())
        End If

        'Tiene contactos habilitados
        tc = Convert.ToInt32(BuscarCampo(nt_ParamEmp, "codigo", $"valor = {45}", 0))
        If tc > 0 Then
            sql = $"SELECT TOP 1 * FROM {nt_CliCon} WHERE codigo = {txtCli.Text}
                    AND tipcon = {tc} ORDER BY codcon"
            Select_Data(sql, "CliCon", ds)
            If ds.Tables("CliCon").Rows.Count() > 0 Then
                Dim fila As DataRow = ds.Tables("CliCon").Rows(0)
                If Not IsDBNull(fila("NomCom")) Then ponTXT(c1, fila("NomCom").ToString())
                If Not IsDBNull(fila("telef1")) Then ponTXT(c1, fila("telef1").ToString())
                If Not IsDBNull(fila("telef2")) Then ponTXT(c1, fila("telef2").ToString())
                If Not IsDBNull(fila("fax")) Then
                    If fila("fax").Trim() <> "" Then ponTXT(c1, "Fax: " & fila("fax").ToString().Trim())
                End If
                If Not IsDBNull(fila("movil")) Then ponTXT(c1, fila("movil").ToString())
            End If
        End If

        If Not ComboSinValor(cbSubCli) Then
            sql = $"SELECT * FROM {nt_CliSub} WHERE codigo = {txtCli.Text} AND subcli = {Convert.ToInt32(cbSubCli.SelectedValue)}"
            Select_Data(sql, "CliSub", ds)
            If ds.Tables("CliSub").Rows.Count() > 0 Then
                Dim fila As DataRow = ds.Tables("CliSub").Rows(0)
                If Not IsDBNull(fila("encargado")) Then ponTXT(c1, fila("encargado").ToString())
                If Not IsDBNull(fila("telefono1")) Then ponTXT(c1, fila("telefono1").ToString())
                If Not IsDBNull(fila("telefono2")) Then ponTXT(c1, fila("telefono2").ToString())
            End If
        End If
        lblDatCli.Text = c1
    End Sub

    Private Sub ponTXT(ByRef cad As String, ByVal c As String)
        If c.Trim() <> "" Then
            Dim partes As New List(Of String)

            ' Si ya había algo en cad lo descomponemos
            If Not String.IsNullOrWhiteSpace(cad) Then
                partes.AddRange(cad.Split({" / "}, StringSplitOptions.None))
            End If

            ' Añadimos el nuevo valor
            partes.Add(c.Trim())

            ' Volvemos a unir todo
            cad = String.Join(" / ", partes)
        End If
    End Sub

    Private Sub txt_TextChanged(sender As Object, e As EventArgs) Handles txtCli.TextChanged
        Dim txt As TextBox = DirectCast(sender, TextBox)

        Select Case txt.Name
            Case "txtCli"
                ' Detener el timer anterior si existe
                If textChangeTimer IsNot Nothing Then
                    textChangeTimer.Stop()
                    textChangeTimer.Dispose()
                End If

                ' Crear nuevo timer con delay de 500ms
                textChangeTimer = New Timer()
                textChangeTimer.Interval = 500
                AddHandler textChangeTimer.Tick, AddressOf OnTextChangeTimerTick
                textChangeTimer.Start()

        End Select
    End Sub

    Private Sub OnTextChangeTimerTick(sender As Object, e As EventArgs)
        ' Detener el timer
        textChangeTimer.Stop()
        textChangeTimer.Dispose()
        textChangeTimer = Nothing

        ' Verificar si el texto ha cambiado desde la última búsqueda
        If txtCli.Text = lastSearchText Then
            Return
        End If

        lastSearchText = txtCli.Text

        ' Procesar el cambio de texto
        ProcessTextChange()
    End Sub

    Private Sub ProcessTextChange()
        Try
            If Not String.IsNullOrWhiteSpace(txtCli.Text) Then
                If BuscarCampo(nt_CliSub, "subcli", $"codigo = {CadSql(txtCli.Text)}", 0) > 0 Then
                    ' Cargar datos en el ComboBox
                    sql = $"SELECT dbo.FormatoNumero(subcli,0,0,1)+' - '+nombre AS nom, subcli AS codigo FROM {nt_CliSub} WHERE codigo = {CadSql(txtCli.Text)} AND activo = 'S' ORDER BY codigo"
                    Select_Data(sql, "Tiendas", ds)

                    With cbSubCli
                        .DataSource = Nothing ' Limpiar DataSource primero
                        .Items.Clear() ' Limpiar items
                        .DataSource = ds.Tables("Tiendas")
                        .DisplayMember = "nom"
                        .ValueMember = "codigo"
                        .SelectedIndex = -1
                    End With
                Else
                    ' Limpiar ComboBox cuando no hay resultados
                    ClearComboBox()
                End If
            Else
                ' Limpiar ComboBox cuando el texto está vacío
                ClearComboBox()
            End If

        Catch ex As Exception
            ' Manejar errores
            MessageBox.Show($"Error al procesar cambio de texto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ClearComboBox()
        End Try
    End Sub
    Private Sub ClearComboBox()
        With cbSubCli
            .DataSource = Nothing
            .Items.Clear()
            .Text = ""
        End With
    End Sub

#End Region
#Region "Inicialización de etiquetas de encabezado"

    Private Sub InicializarEtiquetasEncabezado()
        ' Usar directamente el panel específico del SplitContainer
        Dim contenedorGrid As Control = spGdPed.Panel1

        ' Crear las etiquetas si no existen
        If lblArticulo Is Nothing Then
            lblArticulo = New Label With {
                .Text = "ARTICULO",
                .BackColor = Color.LemonChiffon,
                .ForeColor = Color.RoyalBlue,
                .TextAlign = ContentAlignment.MiddleCenter,
                .BorderStyle = BorderStyle.None,
                .Font = New Font("Gadugi", 8, FontStyle.Bold),
                .Height = 16,
                .Visible = True
            }
            contenedorGrid.Controls.Add(lblArticulo)
            lblArticulo.BringToFront()
        End If

        If lblPedido Is Nothing Then
            lblPedido = New Label With {
                .Text = "PEDIDO",
                .BackColor = Color.Khaki,
                .ForeColor = Color.RoyalBlue,
                .TextAlign = ContentAlignment.MiddleCenter,
                .BorderStyle = BorderStyle.None,
                .Font = New Font("Gadugi", 8, FontStyle.Bold),
                .Height = 16,
                .Visible = True
            }
            contenedorGrid.Controls.Add(lblPedido)
            lblPedido.BringToFront()
        End If

        ' Suscribirse a los eventos del DataGridView
        AddHandler dgPedido.ColumnWidthChanged, AddressOf DgPedido_LayoutChanged
        AddHandler dgPedido.Scroll, AddressOf DgPedido_LayoutChanged
        AddHandler dgPedido.SizeChanged, AddressOf DgPedido_LayoutChanged
        AddHandler dgPedido.LocationChanged, AddressOf DgPedido_LayoutChanged

        ' También suscribirse a eventos del SplitContainer para detectar cambios de tamaño
        AddHandler spGdPed.SplitterMoved, AddressOf DgPedido_LayoutChanged
        AddHandler spGdPed.Panel1.SizeChanged, AddressOf DgPedido_LayoutChanged

        ' Usar un timer para evitar múltiples actualizaciones durante resize
        Dim resizeTimer As New Timer With {.Interval = 10, .Enabled = False}
        AddHandler resizeTimer.Tick, Sub(s, e)
                                         resizeTimer.Stop()
                                         ActualizarPosicionEtiquetas()
                                     End Sub

        ' Eventos del formulario con debounce
        AddHandler Me.Resize, Sub(s, e)
                                  resizeTimer.Stop()
                                  resizeTimer.Start()
                              End Sub

        AddHandler Me.SizeChanged, Sub(s, e)
                                       resizeTimer.Stop()
                                       resizeTimer.Start()
                                   End Sub
    End Sub



#End Region

#Region "Actualización de posiciones"

    Private Sub ActualizarPosicionEtiquetas()
        If actualizandoPosicion OrElse dgPedido Is Nothing OrElse lblArticulo Is Nothing OrElse lblPedido Is Nothing Then
            Return
        End If

        Try
            actualizandoPosicion = True

            ' Suspender layout del panel específico
            spGdPed.Panel1.SuspendLayout()

            ' Verificar que el DataGridView tenga columnas
            If dgPedido.Columns.Count = 0 Then
                lblArticulo.Visible = False
                lblPedido.Visible = False
                Return
            End If

            ' Obtener columnas por índice (basándome en tu imagen)
            ' Ajusta estos índices según tu estructura real
            Dim colCodigo As DataGridViewColumn = Nothing
            Dim colCjs As DataGridViewColumn = Nothing
            Dim colPrecio As DataGridViewColumn = Nothing

            ' Buscar columnas por nombre o usar índices conocidos
            For Each col As DataGridViewColumn In dgPedido.Columns
                Select Case col.Name.ToLower()
                    Case "codart"
                        colCodigo = col
                    Case "cajas"
                        colCjs = col
                    Case "precio"
                        colPrecio = col
                End Select
            Next

            ' Si no se encuentran por nombre, usar índices aproximados
            If colCodigo Is Nothing AndAlso dgPedido.Columns.Count > 1 Then colCodigo = dgPedido.Columns(1)
            If colCjs Is Nothing AndAlso dgPedido.Columns.Count > 3 Then colCjs = dgPedido.Columns(3)
            If colPrecio Is Nothing AndAlso dgPedido.Columns.Count > 7 Then colPrecio = dgPedido.Columns(7)

            If colCodigo Is Nothing OrElse colCjs Is Nothing OrElse colPrecio Is Nothing Then
                Return
            End If

            ' Calcular posiciones RELATIVAS al contenedor del grid, no al formulario
            Dim dgvLocation As Point = dgPedido.Location
            Dim headerHeight As Integer = dgPedido.ColumnHeadersHeight
            Dim rowHeaderWidth As Integer = If(dgPedido.RowHeadersVisible, dgPedido.RowHeadersWidth, 0)

            ' Calcular posición y tamaño para "ARTÍCULO" (relativo al contenedor)
            Dim articuloX As Integer = dgvLocation.X + rowHeaderWidth + GetColumnPosition(colCodigo)
            Dim articuloY As Integer = dgvLocation.Y - lblArticulo.Height
            Dim articuloWidth As Integer = GetColumnPosition(colCjs) + colCjs.Width - GetColumnPosition(colCodigo)

            ' Asegurar valores mínimos
            If articuloWidth < 50 Then articuloWidth = 50
            If articuloX < 0 Then articuloX = dgvLocation.X + rowHeaderWidth

            lblArticulo.Location = New Point(articuloX, articuloY)
            lblArticulo.Size = New Size(articuloWidth, lblArticulo.Height)
            lblArticulo.Visible = True

            ' Calcular posición y tamaño para "PEDIDO" (relativo al contenedor)
            Dim pedidoX As Integer = dgvLocation.X + rowHeaderWidth + GetColumnPosition(colCjs)
            Dim pedidoY As Integer = dgvLocation.Y - lblPedido.Height
            Dim pedidoWidth As Integer = GetColumnPosition(colPrecio) + colPrecio.Width - GetColumnPosition(colCjs)

            ' Asegurar valores mínimos
            If pedidoWidth < 50 Then pedidoWidth = 50
            If pedidoX < 0 Then pedidoX = dgvLocation.X + rowHeaderWidth + GetColumnPosition(colCjs)

            lblPedido.Location = New Point(pedidoX, pedidoY)
            lblPedido.Size = New Size(pedidoWidth, lblPedido.Height)
            lblPedido.Visible = True

        Catch ex As Exception
            ' Manejo silencioso de errores
            System.Diagnostics.Debug.WriteLine($"Error al actualizar etiquetas: {ex.Message}")
        Finally
            actualizandoPosicion = False
            spGdPed.Panel1.ResumeLayout(False)
        End Try
    End Sub

    Private Function GetColumnPosition(column As DataGridViewColumn) As Integer
        If column Is Nothing Then Return 0

        Dim position As Integer = 0

        ' Sumar el ancho de todas las columnas visibles anteriores
        For i As Integer = 0 To column.Index - 1
            If dgPedido.Columns(i).Visible Then
                position += dgPedido.Columns(i).Width
            End If
        Next

        ' Ajustar por el scroll horizontal
        position -= dgPedido.HorizontalScrollingOffset

        Return Math.Max(0, position)
    End Function

    Private Sub DgPedido_LayoutChanged(sender As Object, e As EventArgs)
        ' Usar BeginInvoke para actualizar en el próximo ciclo del mensaje
        Me.BeginInvoke(New Action(AddressOf ActualizarPosicionEtiquetas))
    End Sub

    Public Sub ActualizarEtiquetasEncabezado()
        ActualizarPosicionEtiquetas()
    End Sub

    ' Limpiar recursos al cerrar
    Private Sub PedidosClientes_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If lblArticulo IsNot Nothing Then
            lblArticulo.Dispose()
        End If
        If lblPedido IsNot Nothing Then
            lblPedido.Dispose()
        End If
    End Sub

#End Region

End Class