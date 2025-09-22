<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PedidosClientes
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle13 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PedidosClientes))
        contenido = New SplitContainer()
        Cabecera = New SplitContainer()
        lblTit = New Label()
        lblDatCli = New Label()
        chkMar = New CheckBox()
        chkMie = New CheckBox()
        chkJue = New CheckBox()
        chkVie = New CheckBox()
        chkSab = New CheckBox()
        chkLun = New CheckBox()
        chkPedCer = New CheckBox()
        lblDRep = New Label()
        txtD2 = New TextBox()
        txtD3 = New TextBox()
        lblDtos = New Label()
        txtD1 = New TextBox()
        lblGasTransp = New Label()
        lblNumPed = New Label()
        txtNPedCli = New TextBox()
        txtGasTransp = New TextBox()
        Label19 = New Label()
        cbnotAvis = New ComboBox()
        lblNotAvis = New Label()
        cbTransp = New ComboBox()
        cbForEnv = New ComboBox()
        lblForEnv = New Label()
        lblTransp = New Label()
        txtObs = New TextBox()
        cbRep = New ComboBox()
        cbRuta = New ComboBox()
        lblRuta = New Label()
        cbVend = New ComboBox()
        cbSubCli = New ComboBox()
        txtDatCli = New TextBox()
        txtCli = New TextBox()
        lblVend = New Label()
        lblCli = New Label()
        sep1 = New Label()
        txtFechPed = New MaskedTextBox()
        cbAlm = New ComboBox()
        lblobs = New Label()
        lblRep = New Label()
        txtNumPed = New TextBox()
        lblNum = New Label()
        lblAlm = New Label()
        lblFechaPed = New Label()
        Label4 = New Label()
        Label6 = New Label()
        lblSubCli = New Label()
        SplitContainer1 = New SplitContainer()
        SplitContainer2 = New SplitContainer()
        spGdPed = New SplitContainer()
        dgPedido = New DataGridView()
        numlin = New DataGridViewTextBoxColumn()
        numord = New DataGridViewTextBoxColumn()
        codart = New DataGridViewTextBoxColumn()
        descrip = New DataGridViewTextBoxColumn()
        cajas = New DataGridViewTextBoxColumn()
        unidades = New DataGridViewTextBoxColumn()
        kilos = New DataGridViewTextBoxColumn()
        precio = New DataGridViewTextBoxColumn()
        dtound = New DataGridViewTextBoxColumn()
        dtopor = New DataGridViewTextBoxColumn()
        prcneto = New DataGridViewTextBoxColumn()
        importe = New DataGridViewTextBoxColumn()
        tipiva = New DataGridViewTextBoxColumn()
        cerrado = New DataGridViewTextBoxColumn()
        tipprec = New DataGridViewTextBoxColumn()
        observac = New DataGridViewTextBoxColumn()
        undcaj = New DataGridViewTextBoxColumn()
        kilcaj = New DataGridViewTextBoxColumn()
        kilund = New DataGridViewTextBoxColumn()
        impesp = New DataGridViewTextBoxColumn()
        tipalm = New DataGridViewTextBoxColumn()
        campo_c = New DataGridViewTextBoxColumn()
        campo_u = New DataGridViewTextBoxColumn()
        campo_k = New DataGridViewTextBoxColumn()
        lote_tr = New DataGridViewTextBoxColumn()
        fchcad_tr = New DataGridViewTextBoxColumn()
        codtraz_tr = New DataGridViewTextBoxColumn()
        Label7 = New Label()
        dgPres = New DataGridView()
        numlin1 = New DataGridViewTextBoxColumn()
        numlin2 = New DataGridViewTextBoxColumn()
        codartorig = New DataGridViewTextBoxColumn()
        nomartorig = New DataGridViewTextBoxColumn()
        presprod = New DataGridViewTextBoxColumn()
        nompresprod = New DataGridViewTextBoxColumn()
        sala = New DataGridViewTextBoxColumn()
        nomsala = New DataGridViewTextBoxColumn()
        observacPres = New DataGridViewTextBoxColumn()
        lbl = New Label()
        SplitContainer4 = New SplitContainer()
        dgUltVenArt = New DataGridView()
        fechaVA = New DataGridViewTextBoxColumn()
        dto1VA = New DataGridViewTextBoxColumn()
        dto2AV = New DataGridViewTextBoxColumn()
        dto3AV = New DataGridViewTextBoxColumn()
        cajasAV = New DataGridViewTextBoxColumn()
        unidadesAV = New DataGridViewTextBoxColumn()
        kilosAV = New DataGridViewTextBoxColumn()
        precioAV = New DataGridViewTextBoxColumn()
        dtoundAV = New DataGridViewTextBoxColumn()
        dtoporAV = New DataGridViewTextBoxColumn()
        importeAV = New DataGridViewTextBoxColumn()
        tipprecAV = New DataGridViewTextBoxColumn()
        prnetoAV = New DataGridViewTextBoxColumn()
        loteAV = New DataGridViewTextBoxColumn()
        fchcadAV = New DataGridViewTextBoxColumn()
        codfacAV = New DataGridViewTextBoxColumn()
        codalbAV = New DataGridViewTextBoxColumn()
        numordAV = New DataGridViewTextBoxColumn()
        lblUltVenArt = New Label()
        dgUltVenCli = New DataGridView()
        fechaVC = New DataGridViewTextBoxColumn()
        dto1VC = New DataGridViewTextBoxColumn()
        dto2VC = New DataGridViewTextBoxColumn()
        dto3VC = New DataGridViewTextBoxColumn()
        codVC = New DataGridViewTextBoxColumn()
        descripVC = New DataGridViewTextBoxColumn()
        cajasVC = New DataGridViewTextBoxColumn()
        unidadesVC = New DataGridViewTextBoxColumn()
        kilosVC = New DataGridViewTextBoxColumn()
        precioVC = New DataGridViewTextBoxColumn()
        dtoundVC = New DataGridViewTextBoxColumn()
        dtoporVC = New DataGridViewTextBoxColumn()
        importeVC = New DataGridViewTextBoxColumn()
        tipprecVC = New DataGridViewTextBoxColumn()
        prnetoVC = New DataGridViewTextBoxColumn()
        loteVC = New DataGridViewTextBoxColumn()
        fchcadVC = New DataGridViewTextBoxColumn()
        codfacVC = New DataGridViewTextBoxColumn()
        codalbVC = New DataGridViewTextBoxColumn()
        numordVC = New DataGridViewTextBoxColumn()
        lblUltVen = New Label()
        SplitContainer5 = New SplitContainer()
        SplitContainer6 = New SplitContainer()
        dgArtServ = New DataGridView()
        numlin2AS = New DataGridViewTextBoxColumn()
        fecha = New DataGridViewTextBoxColumn()
        cajasAS = New DataGridViewTextBoxColumn()
        unidadesAS = New DataGridViewTextBoxColumn()
        kilosAS = New DataGridViewTextBoxColumn()
        codfac = New DataGridViewTextBoxColumn()
        codalb = New DataGridViewTextBoxColumn()
        nlalb = New DataGridViewTextBoxColumn()
        lblArtServ = New Label()
        dgConAcum = New DataGridView()
        codartCon = New DataGridViewTextBoxColumn()
        descripCon = New DataGridViewTextBoxColumn()
        cajasCon = New DataGridViewTextBoxColumn()
        unidadesCon = New DataGridViewTextBoxColumn()
        kilosCon = New DataGridViewTextBoxColumn()
        tipprecCon = New DataGridViewTextBoxColumn()
        prmedioCon = New DataGridViewTextBoxColumn()
        importeCon = New DataGridViewTextBoxColumn()
        lblConAcum = New Label()
        gpbRiesgo = New GroupBox()
        txtRiConc = New TextBox()
        txtRiExce = New TextBox()
        lblCobPdt = New Label()
        lblImpag = New Label()
        lblCobCart = New Label()
        lblRem = New Label()
        lblRiConc = New Label()
        Label8 = New Label()
        lblTot = New Label()
        lblRiAlb = New Label()
        txtRiImpag = New TextBox()
        txtRiCobCart = New TextBox()
        txtRiTot = New TextBox()
        txtRiRem = New TextBox()
        txtRiCobPte = New TextBox()
        txtRiAlb = New TextBox()
        GroupBox7 = New GroupBox()
        Label57 = New Label()
        Label56 = New Label()
        Label55 = New Label()
        Label54 = New Label()
        Button4 = New Button()
        txtPrVenMedM = New Label()
        txtPrVenMedR = New Label()
        txtPrVenMedA = New Label()
        Label49 = New Label()
        Label50 = New Label()
        Label51 = New Label()
        txtPrCosMedM = New Label()
        txtPrCosMedR = New Label()
        txtPrCosMedA = New Label()
        txtPrCosTransM = New Label()
        txtPrCosTransR = New Label()
        txtPrCosTransA = New Label()
        txtPrCosEntM = New Label()
        txtPrCosEntR = New Label()
        txtPrCosEntA = New Label()
        CType(contenido, ComponentModel.ISupportInitialize).BeginInit()
        contenido.Panel1.SuspendLayout()
        contenido.Panel2.SuspendLayout()
        contenido.SuspendLayout()
        CType(Cabecera, ComponentModel.ISupportInitialize).BeginInit()
        Cabecera.Panel1.SuspendLayout()
        Cabecera.Panel2.SuspendLayout()
        Cabecera.SuspendLayout()
        CType(SplitContainer1, ComponentModel.ISupportInitialize).BeginInit()
        SplitContainer1.Panel1.SuspendLayout()
        SplitContainer1.Panel2.SuspendLayout()
        SplitContainer1.SuspendLayout()
        CType(SplitContainer2, ComponentModel.ISupportInitialize).BeginInit()
        SplitContainer2.Panel1.SuspendLayout()
        SplitContainer2.Panel2.SuspendLayout()
        SplitContainer2.SuspendLayout()
        CType(spGdPed, ComponentModel.ISupportInitialize).BeginInit()
        spGdPed.Panel1.SuspendLayout()
        spGdPed.Panel2.SuspendLayout()
        spGdPed.SuspendLayout()
        CType(dgPedido, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgPres, ComponentModel.ISupportInitialize).BeginInit()
        CType(SplitContainer4, ComponentModel.ISupportInitialize).BeginInit()
        SplitContainer4.Panel1.SuspendLayout()
        SplitContainer4.Panel2.SuspendLayout()
        SplitContainer4.SuspendLayout()
        CType(dgUltVenArt, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgUltVenCli, ComponentModel.ISupportInitialize).BeginInit()
        CType(SplitContainer5, ComponentModel.ISupportInitialize).BeginInit()
        SplitContainer5.Panel1.SuspendLayout()
        SplitContainer5.Panel2.SuspendLayout()
        SplitContainer5.SuspendLayout()
        CType(SplitContainer6, ComponentModel.ISupportInitialize).BeginInit()
        SplitContainer6.Panel1.SuspendLayout()
        SplitContainer6.Panel2.SuspendLayout()
        SplitContainer6.SuspendLayout()
        CType(dgArtServ, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgConAcum, ComponentModel.ISupportInitialize).BeginInit()
        gpbRiesgo.SuspendLayout()
        GroupBox7.SuspendLayout()
        SuspendLayout()
        ' 
        ' contenido
        ' 
        contenido.BackColor = Color.Transparent
        contenido.Dock = DockStyle.Fill
        contenido.IsSplitterFixed = True
        contenido.Location = New Point(0, 0)
        contenido.Name = "contenido"
        contenido.Orientation = Orientation.Horizontal
        ' 
        ' contenido.Panel1
        ' 
        contenido.Panel1.BackColor = Color.LightSteelBlue
        contenido.Panel1.Controls.Add(Cabecera)
        ' 
        ' contenido.Panel2
        ' 
        contenido.Panel2.BackColor = Color.AliceBlue
        contenido.Panel2.Controls.Add(SplitContainer1)
        contenido.Panel2.Padding = New Padding(10, 11, 20, 11)
        contenido.Size = New Size(1684, 918)
        contenido.SplitterDistance = 213
        contenido.SplitterWidth = 1
        contenido.TabIndex = 3
        ' 
        ' Cabecera
        ' 
        Cabecera.Dock = DockStyle.Fill
        Cabecera.IsSplitterFixed = True
        Cabecera.Location = New Point(0, 0)
        Cabecera.Name = "Cabecera"
        Cabecera.Orientation = Orientation.Horizontal
        ' 
        ' Cabecera.Panel1
        ' 
        Cabecera.Panel1.BackColor = Color.Bisque
        Cabecera.Panel1.Controls.Add(lblTit)
        ' 
        ' Cabecera.Panel2
        ' 
        Cabecera.Panel2.BackColor = Color.LightSteelBlue
        Cabecera.Panel2.Controls.Add(lblDatCli)
        Cabecera.Panel2.Controls.Add(chkMar)
        Cabecera.Panel2.Controls.Add(chkMie)
        Cabecera.Panel2.Controls.Add(chkJue)
        Cabecera.Panel2.Controls.Add(chkVie)
        Cabecera.Panel2.Controls.Add(chkSab)
        Cabecera.Panel2.Controls.Add(chkLun)
        Cabecera.Panel2.Controls.Add(chkPedCer)
        Cabecera.Panel2.Controls.Add(lblDRep)
        Cabecera.Panel2.Controls.Add(txtD2)
        Cabecera.Panel2.Controls.Add(txtD3)
        Cabecera.Panel2.Controls.Add(lblDtos)
        Cabecera.Panel2.Controls.Add(txtD1)
        Cabecera.Panel2.Controls.Add(lblGasTransp)
        Cabecera.Panel2.Controls.Add(lblNumPed)
        Cabecera.Panel2.Controls.Add(txtNPedCli)
        Cabecera.Panel2.Controls.Add(txtGasTransp)
        Cabecera.Panel2.Controls.Add(Label19)
        Cabecera.Panel2.Controls.Add(cbnotAvis)
        Cabecera.Panel2.Controls.Add(lblNotAvis)
        Cabecera.Panel2.Controls.Add(cbTransp)
        Cabecera.Panel2.Controls.Add(cbForEnv)
        Cabecera.Panel2.Controls.Add(lblForEnv)
        Cabecera.Panel2.Controls.Add(lblTransp)
        Cabecera.Panel2.Controls.Add(txtObs)
        Cabecera.Panel2.Controls.Add(cbRep)
        Cabecera.Panel2.Controls.Add(cbRuta)
        Cabecera.Panel2.Controls.Add(lblRuta)
        Cabecera.Panel2.Controls.Add(cbVend)
        Cabecera.Panel2.Controls.Add(cbSubCli)
        Cabecera.Panel2.Controls.Add(txtDatCli)
        Cabecera.Panel2.Controls.Add(txtCli)
        Cabecera.Panel2.Controls.Add(lblVend)
        Cabecera.Panel2.Controls.Add(lblCli)
        Cabecera.Panel2.Controls.Add(sep1)
        Cabecera.Panel2.Controls.Add(txtFechPed)
        Cabecera.Panel2.Controls.Add(cbAlm)
        Cabecera.Panel2.Controls.Add(lblobs)
        Cabecera.Panel2.Controls.Add(lblRep)
        Cabecera.Panel2.Controls.Add(txtNumPed)
        Cabecera.Panel2.Controls.Add(lblNum)
        Cabecera.Panel2.Controls.Add(lblAlm)
        Cabecera.Panel2.Controls.Add(lblFechaPed)
        Cabecera.Panel2.Controls.Add(Label4)
        Cabecera.Panel2.Controls.Add(Label6)
        Cabecera.Panel2.Controls.Add(lblSubCli)
        Cabecera.Size = New Size(1684, 213)
        Cabecera.SplitterDistance = 51
        Cabecera.SplitterWidth = 1
        Cabecera.TabIndex = 0
        ' 
        ' lblTit
        ' 
        lblTit.BackColor = Color.Bisque
        lblTit.Dock = DockStyle.Fill
        lblTit.Font = New Font("Gadugi", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTit.ForeColor = Color.RoyalBlue
        lblTit.ImageAlign = ContentAlignment.MiddleRight
        lblTit.Location = New Point(0, 0)
        lblTit.Name = "lblTit"
        lblTit.Size = New Size(1684, 51)
        lblTit.TabIndex = 0
        lblTit.Text = "PEDIDOS DE CLIENTES"
        lblTit.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblDatCli
        ' 
        lblDatCli.AutoSize = True
        lblDatCli.BackColor = Color.Transparent
        lblDatCli.Font = New Font("Gadugi", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDatCli.ForeColor = Color.RoyalBlue
        lblDatCli.Location = New Point(216, 130)
        lblDatCli.Name = "lblDatCli"
        lblDatCli.Size = New Size(46, 16)
        lblDatCli.TabIndex = 102
        lblDatCli.Text = "Cliente"
        ' 
        ' chkMar
        ' 
        chkMar.AutoSize = True
        chkMar.FlatAppearance.CheckedBackColor = Color.Snow
        chkMar.FlatStyle = FlatStyle.Flat
        chkMar.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        chkMar.ForeColor = Color.RoyalBlue
        chkMar.Location = New Point(1400, 102)
        chkMar.Name = "chkMar"
        chkMar.Size = New Size(48, 21)
        chkMar.TabIndex = 101
        chkMar.Text = "Mar"
        chkMar.UseVisualStyleBackColor = True
        ' 
        ' chkMie
        ' 
        chkMie.AutoSize = True
        chkMie.FlatAppearance.CheckedBackColor = Color.Snow
        chkMie.FlatStyle = FlatStyle.Flat
        chkMie.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        chkMie.ForeColor = Color.RoyalBlue
        chkMie.Location = New Point(1452, 102)
        chkMie.Name = "chkMie"
        chkMie.Size = New Size(52, 21)
        chkMie.TabIndex = 100
        chkMie.Text = "Mier"
        chkMie.UseVisualStyleBackColor = True
        ' 
        ' chkJue
        ' 
        chkJue.AutoSize = True
        chkJue.FlatAppearance.CheckedBackColor = Color.Snow
        chkJue.FlatStyle = FlatStyle.Flat
        chkJue.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        chkJue.ForeColor = Color.RoyalBlue
        chkJue.Location = New Point(1508, 102)
        chkJue.Name = "chkJue"
        chkJue.Size = New Size(45, 21)
        chkJue.TabIndex = 99
        chkJue.Text = "Jue"
        chkJue.UseVisualStyleBackColor = True
        ' 
        ' chkVie
        ' 
        chkVie.AutoSize = True
        chkVie.FlatAppearance.CheckedBackColor = Color.Snow
        chkVie.FlatStyle = FlatStyle.Flat
        chkVie.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        chkVie.ForeColor = Color.RoyalBlue
        chkVie.Location = New Point(1557, 102)
        chkVie.Name = "chkVie"
        chkVie.Size = New Size(44, 21)
        chkVie.TabIndex = 98
        chkVie.Text = "Vie"
        chkVie.UseVisualStyleBackColor = True
        ' 
        ' chkSab
        ' 
        chkSab.AutoSize = True
        chkSab.FlatAppearance.CheckedBackColor = Color.Snow
        chkSab.FlatStyle = FlatStyle.Flat
        chkSab.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        chkSab.ForeColor = Color.RoyalBlue
        chkSab.Location = New Point(1605, 102)
        chkSab.Name = "chkSab"
        chkSab.Size = New Size(46, 21)
        chkSab.TabIndex = 97
        chkSab.Text = "Sab"
        chkSab.UseVisualStyleBackColor = True
        ' 
        ' chkLun
        ' 
        chkLun.AutoSize = True
        chkLun.FlatAppearance.CheckedBackColor = Color.Snow
        chkLun.FlatStyle = FlatStyle.Flat
        chkLun.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        chkLun.ForeColor = Color.RoyalBlue
        chkLun.Location = New Point(1349, 102)
        chkLun.Name = "chkLun"
        chkLun.Size = New Size(47, 21)
        chkLun.TabIndex = 96
        chkLun.Text = "Lun"
        chkLun.UseVisualStyleBackColor = True
        ' 
        ' chkPedCer
        ' 
        chkPedCer.AutoSize = True
        chkPedCer.FlatAppearance.CheckedBackColor = Color.Snow
        chkPedCer.FlatStyle = FlatStyle.Flat
        chkPedCer.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        chkPedCer.ForeColor = Color.RoyalBlue
        chkPedCer.Location = New Point(16, 128)
        chkPedCer.Name = "chkPedCer"
        chkPedCer.Size = New Size(84, 21)
        chkPedCer.TabIndex = 95
        chkPedCer.Text = "CERRADO"
        chkPedCer.UseVisualStyleBackColor = True
        ' 
        ' lblDRep
        ' 
        lblDRep.AutoSize = True
        lblDRep.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDRep.ForeColor = Color.RoyalBlue
        lblDRep.Location = New Point(1349, 77)
        lblDRep.Name = "lblDRep"
        lblDRep.Size = New Size(103, 17)
        lblDRep.TabIndex = 94
        lblDRep.Text = "Días de reparto"
        ' 
        ' txtD2
        ' 
        txtD2.BackColor = Color.Snow
        txtD2.BorderStyle = BorderStyle.FixedSingle
        txtD2.Font = New Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtD2.Location = New Point(1223, 101)
        txtD2.MaximumSize = New Size(220, 95)
        txtD2.Multiline = True
        txtD2.Name = "txtD2"
        txtD2.Size = New Size(55, 27)
        txtD2.TabIndex = 93
        ' 
        ' txtD3
        ' 
        txtD3.BackColor = Color.Snow
        txtD3.BorderStyle = BorderStyle.FixedSingle
        txtD3.Font = New Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtD3.Location = New Point(1283, 101)
        txtD3.MaximumSize = New Size(220, 95)
        txtD3.Multiline = True
        txtD3.Name = "txtD3"
        txtD3.Size = New Size(55, 27)
        txtD3.TabIndex = 92
        ' 
        ' lblDtos
        ' 
        lblDtos.AutoSize = True
        lblDtos.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDtos.ForeColor = Color.RoyalBlue
        lblDtos.Location = New Point(1163, 77)
        lblDtos.Name = "lblDtos"
        lblDtos.Size = New Size(94, 17)
        lblDtos.TabIndex = 91
        lblDtos.Text = "% Descuentos"
        ' 
        ' txtD1
        ' 
        txtD1.BackColor = Color.Snow
        txtD1.BorderStyle = BorderStyle.FixedSingle
        txtD1.Font = New Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtD1.Location = New Point(1163, 101)
        txtD1.MaximumSize = New Size(220, 95)
        txtD1.Multiline = True
        txtD1.Name = "txtD1"
        txtD1.Size = New Size(55, 27)
        txtD1.TabIndex = 90
        ' 
        ' lblGasTransp
        ' 
        lblGasTransp.AutoSize = True
        lblGasTransp.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblGasTransp.ForeColor = Color.RoyalBlue
        lblGasTransp.Location = New Point(1163, 13)
        lblGasTransp.Name = "lblGasTransp"
        lblGasTransp.Size = New Size(117, 17)
        lblGasTransp.TabIndex = 89
        lblGasTransp.Text = "Gastos transporte"
        ' 
        ' lblNumPed
        ' 
        lblNumPed.AutoSize = True
        lblNumPed.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNumPed.ForeColor = Color.RoyalBlue
        lblNumPed.Location = New Point(1349, 13)
        lblNumPed.Name = "lblNumPed"
        lblNumPed.Size = New Size(134, 17)
        lblNumPed.TabIndex = 88
        lblNumPed.Text = "Num. pedido cliente"
        ' 
        ' txtNPedCli
        ' 
        txtNPedCli.BackColor = Color.Snow
        txtNPedCli.BorderStyle = BorderStyle.FixedSingle
        txtNPedCli.Font = New Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtNPedCli.Location = New Point(1349, 37)
        txtNPedCli.MaximumSize = New Size(220, 95)
        txtNPedCli.Multiline = True
        txtNPedCli.Name = "txtNPedCli"
        txtNPedCli.Size = New Size(176, 27)
        txtNPedCli.TabIndex = 87
        ' 
        ' txtGasTransp
        ' 
        txtGasTransp.BackColor = Color.Snow
        txtGasTransp.BorderStyle = BorderStyle.FixedSingle
        txtGasTransp.Font = New Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtGasTransp.Location = New Point(1163, 37)
        txtGasTransp.MaximumSize = New Size(220, 95)
        txtGasTransp.Multiline = True
        txtGasTransp.Name = "txtGasTransp"
        txtGasTransp.Size = New Size(176, 27)
        txtGasTransp.TabIndex = 86
        ' 
        ' Label19
        ' 
        Label19.BackColor = Color.SteelBlue
        Label19.Location = New Point(1149, 17)
        Label19.Name = "Label19"
        Label19.Size = New Size(1, 107)
        Label19.TabIndex = 85
        ' 
        ' cbnotAvis
        ' 
        cbnotAvis.BackColor = Color.Snow
        cbnotAvis.FlatStyle = FlatStyle.Flat
        cbnotAvis.Font = New Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cbnotAvis.FormattingEnabled = True
        cbnotAvis.Location = New Point(957, 95)
        cbnotAvis.Name = "cbnotAvis"
        cbnotAvis.Size = New Size(176, 24)
        cbnotAvis.TabIndex = 84
        cbnotAvis.Tag = "3"
        ' 
        ' lblNotAvis
        ' 
        lblNotAvis.AutoSize = True
        lblNotAvis.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNotAvis.ForeColor = Color.RoyalBlue
        lblNotAvis.Location = New Point(887, 99)
        lblNotAvis.Name = "lblNotAvis"
        lblNotAvis.Size = New Size(69, 17)
        lblNotAvis.TabIndex = 83
        lblNotAvis.Text = "Not. Avis."
        ' 
        ' cbTransp
        ' 
        cbTransp.BackColor = Color.Snow
        cbTransp.FlatStyle = FlatStyle.Flat
        cbTransp.Font = New Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cbTransp.FormattingEnabled = True
        cbTransp.Location = New Point(957, 58)
        cbTransp.Name = "cbTransp"
        cbTransp.Size = New Size(176, 24)
        cbTransp.TabIndex = 82
        cbTransp.Tag = "3"
        ' 
        ' cbForEnv
        ' 
        cbForEnv.BackColor = Color.Snow
        cbForEnv.FlatStyle = FlatStyle.Flat
        cbForEnv.Font = New Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cbForEnv.FormattingEnabled = True
        cbForEnv.Location = New Point(957, 21)
        cbForEnv.Name = "cbForEnv"
        cbForEnv.Size = New Size(176, 24)
        cbForEnv.TabIndex = 81
        cbForEnv.Tag = "3"
        ' 
        ' lblForEnv
        ' 
        lblForEnv.AutoSize = True
        lblForEnv.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblForEnv.ForeColor = Color.RoyalBlue
        lblForEnv.Location = New Point(887, 26)
        lblForEnv.Name = "lblForEnv"
        lblForEnv.Size = New Size(62, 17)
        lblForEnv.TabIndex = 80
        lblForEnv.Text = "For. Env."
        ' 
        ' lblTransp
        ' 
        lblTransp.AutoSize = True
        lblTransp.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTransp.ForeColor = Color.RoyalBlue
        lblTransp.Location = New Point(887, 62)
        lblTransp.Name = "lblTransp"
        lblTransp.Size = New Size(54, 17)
        lblTransp.TabIndex = 79
        lblTransp.Text = "Transp."
        ' 
        ' txtObs
        ' 
        txtObs.BackColor = Color.Snow
        txtObs.BorderStyle = BorderStyle.FixedSingle
        txtObs.Font = New Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtObs.Location = New Point(656, 95)
        txtObs.MaximumSize = New Size(220, 95)
        txtObs.Multiline = True
        txtObs.Name = "txtObs"
        txtObs.Size = New Size(208, 27)
        txtObs.TabIndex = 77
        ' 
        ' cbRep
        ' 
        cbRep.BackColor = Color.Snow
        cbRep.FlatStyle = FlatStyle.Flat
        cbRep.Font = New Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cbRep.FormattingEnabled = True
        cbRep.Location = New Point(656, 60)
        cbRep.Name = "cbRep"
        cbRep.Size = New Size(208, 24)
        cbRep.TabIndex = 76
        cbRep.Tag = "3"
        ' 
        ' cbRuta
        ' 
        cbRuta.BackColor = Color.Snow
        cbRuta.FlatStyle = FlatStyle.Flat
        cbRuta.Font = New Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cbRuta.FormattingEnabled = True
        cbRuta.Location = New Point(656, 21)
        cbRuta.Name = "cbRuta"
        cbRuta.Size = New Size(208, 24)
        cbRuta.TabIndex = 75
        cbRuta.Tag = "3"
        ' 
        ' lblRuta
        ' 
        lblRuta.AutoSize = True
        lblRuta.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblRuta.ForeColor = Color.RoyalBlue
        lblRuta.Location = New Point(594, 26)
        lblRuta.Name = "lblRuta"
        lblRuta.Size = New Size(36, 17)
        lblRuta.TabIndex = 74
        lblRuta.Text = "Ruta"
        ' 
        ' cbVend
        ' 
        cbVend.BackColor = Color.Snow
        cbVend.FlatStyle = FlatStyle.Flat
        cbVend.Font = New Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cbVend.FormattingEnabled = True
        cbVend.Location = New Point(288, 95)
        cbVend.Name = "cbVend"
        cbVend.Size = New Size(284, 24)
        cbVend.TabIndex = 72
        cbVend.Tag = "3"
        ' 
        ' cbSubCli
        ' 
        cbSubCli.BackColor = Color.Snow
        cbSubCli.FlatStyle = FlatStyle.Flat
        cbSubCli.Font = New Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cbSubCli.FormattingEnabled = True
        cbSubCli.Location = New Point(288, 60)
        cbSubCli.Name = "cbSubCli"
        cbSubCli.Size = New Size(284, 24)
        cbSubCli.TabIndex = 71
        cbSubCli.Tag = "3"
        ' 
        ' txtDatCli
        ' 
        txtDatCli.BackColor = Color.Snow
        txtDatCli.BorderStyle = BorderStyle.FixedSingle
        txtDatCli.Font = New Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtDatCli.Location = New Point(352, 21)
        txtDatCli.MaximumSize = New Size(220, 95)
        txtDatCli.MinimumSize = New Size(220, 27)
        txtDatCli.Multiline = True
        txtDatCli.Name = "txtDatCli"
        txtDatCli.Size = New Size(220, 27)
        txtDatCli.TabIndex = 70
        ' 
        ' txtCli
        ' 
        txtCli.BackColor = Color.Snow
        txtCli.BorderStyle = BorderStyle.FixedSingle
        txtCli.Font = New Font("Gadugi", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCli.Location = New Point(288, 21)
        txtCli.Name = "txtCli"
        txtCli.Size = New Size(60, 25)
        txtCli.TabIndex = 68
        ' 
        ' lblVend
        ' 
        lblVend.AutoSize = True
        lblVend.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblVend.ForeColor = Color.RoyalBlue
        lblVend.Location = New Point(216, 99)
        lblVend.Name = "lblVend"
        lblVend.Size = New Size(68, 17)
        lblVend.TabIndex = 66
        lblVend.Text = "Vendedor"
        ' 
        ' lblCli
        ' 
        lblCli.AutoSize = True
        lblCli.BackColor = Color.Transparent
        lblCli.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCli.ForeColor = Color.RoyalBlue
        lblCli.Location = New Point(216, 26)
        lblCli.Name = "lblCli"
        lblCli.Size = New Size(51, 17)
        lblCli.TabIndex = 64
        lblCli.Text = "Cliente"
        ' 
        ' sep1
        ' 
        sep1.BackColor = Color.SteelBlue
        sep1.Location = New Point(198, 17)
        sep1.Name = "sep1"
        sep1.Size = New Size(1, 107)
        sep1.TabIndex = 63
        ' 
        ' txtFechPed
        ' 
        txtFechPed.BackColor = Color.Snow
        txtFechPed.BorderStyle = BorderStyle.FixedSingle
        txtFechPed.Font = New Font("Gadugi", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtFechPed.Location = New Point(88, 19)
        txtFechPed.Mask = "00/00/0000"
        txtFechPed.Name = "txtFechPed"
        txtFechPed.Size = New Size(96, 25)
        txtFechPed.TabIndex = 52
        txtFechPed.Tag = "Fecha de alta"
        txtFechPed.TextAlign = HorizontalAlignment.Center
        txtFechPed.ValidatingType = GetType(Date)
        ' 
        ' cbAlm
        ' 
        cbAlm.BackColor = Color.Snow
        cbAlm.FlatStyle = FlatStyle.Flat
        cbAlm.Font = New Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cbAlm.FormattingEnabled = True
        cbAlm.Location = New Point(88, 58)
        cbAlm.Name = "cbAlm"
        cbAlm.Size = New Size(96, 24)
        cbAlm.TabIndex = 49
        cbAlm.Tag = "3"
        ' 
        ' lblobs
        ' 
        lblobs.AutoSize = True
        lblobs.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblobs.ForeColor = Color.RoyalBlue
        lblobs.Location = New Point(594, 99)
        lblobs.Name = "lblobs"
        lblobs.Size = New Size(55, 17)
        lblobs.TabIndex = 7
        lblobs.Text = "Observ."
        ' 
        ' lblRep
        ' 
        lblRep.AutoSize = True
        lblRep.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblRep.ForeColor = Color.RoyalBlue
        lblRep.Location = New Point(594, 62)
        lblRep.Name = "lblRep"
        lblRep.Size = New Size(52, 17)
        lblRep.TabIndex = 6
        lblRep.Text = "Repart."
        ' 
        ' txtNumPed
        ' 
        txtNumPed.BackColor = Color.Snow
        txtNumPed.BorderStyle = BorderStyle.FixedSingle
        txtNumPed.Font = New Font("Gadugi", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtNumPed.Location = New Point(87, 93)
        txtNumPed.Name = "txtNumPed"
        txtNumPed.Size = New Size(97, 25)
        txtNumPed.TabIndex = 4
        ' 
        ' lblNum
        ' 
        lblNum.AutoSize = True
        lblNum.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNum.ForeColor = Color.RoyalBlue
        lblNum.Location = New Point(16, 97)
        lblNum.Name = "lblNum"
        lblNum.Size = New Size(58, 17)
        lblNum.TabIndex = 2
        lblNum.Text = "Número"
        ' 
        ' lblAlm
        ' 
        lblAlm.AutoSize = True
        lblAlm.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAlm.ForeColor = Color.RoyalBlue
        lblAlm.Location = New Point(16, 60)
        lblAlm.Name = "lblAlm"
        lblAlm.Size = New Size(61, 17)
        lblAlm.TabIndex = 1
        lblAlm.Text = "Almacén"
        ' 
        ' lblFechaPed
        ' 
        lblFechaPed.AutoSize = True
        lblFechaPed.BackColor = Color.Transparent
        lblFechaPed.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFechaPed.ForeColor = Color.RoyalBlue
        lblFechaPed.Location = New Point(16, 23)
        lblFechaPed.Name = "lblFechaPed"
        lblFechaPed.Size = New Size(43, 17)
        lblFechaPed.TabIndex = 0
        lblFechaPed.Text = "Fecha"
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.SteelBlue
        Label4.Location = New Point(877, 17)
        Label4.Name = "Label4"
        Label4.Size = New Size(1, 107)
        Label4.TabIndex = 78
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.SteelBlue
        Label6.Location = New Point(584, 17)
        Label6.Name = "Label6"
        Label6.Size = New Size(1, 107)
        Label6.TabIndex = 73
        ' 
        ' lblSubCli
        ' 
        lblSubCli.AutoSize = True
        lblSubCli.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSubCli.ForeColor = Color.RoyalBlue
        lblSubCli.Location = New Point(216, 64)
        lblSubCli.Name = "lblSubCli"
        lblSubCli.Size = New Size(51, 17)
        lblSubCli.TabIndex = 65
        lblSubCli.Text = "SubCli."
        ' 
        ' SplitContainer1
        ' 
        SplitContainer1.Dock = DockStyle.Fill
        SplitContainer1.Location = New Point(10, 11)
        SplitContainer1.Name = "SplitContainer1"
        ' 
        ' SplitContainer1.Panel1
        ' 
        SplitContainer1.Panel1.Controls.Add(SplitContainer2)
        ' 
        ' SplitContainer1.Panel2
        ' 
        SplitContainer1.Panel2.Controls.Add(SplitContainer5)
        SplitContainer1.Size = New Size(1654, 682)
        SplitContainer1.SplitterDistance = 1004
        SplitContainer1.TabIndex = 0
        ' 
        ' SplitContainer2
        ' 
        SplitContainer2.Dock = DockStyle.Fill
        SplitContainer2.Location = New Point(0, 0)
        SplitContainer2.Name = "SplitContainer2"
        SplitContainer2.Orientation = Orientation.Horizontal
        ' 
        ' SplitContainer2.Panel1
        ' 
        SplitContainer2.Panel1.Controls.Add(spGdPed)
        ' 
        ' SplitContainer2.Panel2
        ' 
        SplitContainer2.Panel2.Controls.Add(SplitContainer4)
        SplitContainer2.Size = New Size(1004, 682)
        SplitContainer2.SplitterDistance = 427
        SplitContainer2.TabIndex = 0
        ' 
        ' spGdPed
        ' 
        spGdPed.Dock = DockStyle.Fill
        spGdPed.Location = New Point(0, 0)
        spGdPed.Name = "spGdPed"
        spGdPed.Orientation = Orientation.Horizontal
        ' 
        ' spGdPed.Panel1
        ' 
        spGdPed.Panel1.Controls.Add(dgPedido)
        spGdPed.Panel1.Controls.Add(Label7)
        ' 
        ' spGdPed.Panel2
        ' 
        spGdPed.Panel2.Controls.Add(dgPres)
        spGdPed.Panel2.Controls.Add(lbl)
        spGdPed.Size = New Size(1004, 427)
        spGdPed.SplitterDistance = 348
        spGdPed.TabIndex = 0
        ' 
        ' dgPedido
        ' 
        DataGridViewCellStyle1.BackColor = Color.AliceBlue
        dgPedido.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgPedido.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgPedido.BackgroundColor = Color.AliceBlue
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.Bisque
        DataGridViewCellStyle2.Font = New Font("Gadugi", 8F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = Color.LightSteelBlue
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        dgPedido.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgPedido.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgPedido.Columns.AddRange(New DataGridViewColumn() {numlin, numord, codart, descrip, cajas, unidades, kilos, precio, dtound, dtopor, prcneto, importe, tipiva, cerrado, tipprec, observac, undcaj, kilcaj, kilund, impesp, tipalm, campo_c, campo_u, campo_k, lote_tr, fchcad_tr, codtraz_tr})
        DataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = Color.White
        DataGridViewCellStyle8.Font = New Font("Gadugi", 8F)
        DataGridViewCellStyle8.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle8.SelectionBackColor = Color.LightSteelBlue
        DataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = DataGridViewTriState.False
        dgPedido.DefaultCellStyle = DataGridViewCellStyle8
        dgPedido.Dock = DockStyle.Top
        dgPedido.Location = New Point(0, 16)
        dgPedido.Name = "dgPedido"
        dgPedido.RowHeadersVisible = False
        dgPedido.RowHeadersWidth = 20
        dgPedido.Size = New Size(1004, 272)
        dgPedido.TabIndex = 0
        ' 
        ' numlin
        ' 
        numlin.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        numlin.DataPropertyName = "numlin"
        numlin.HeaderText = "NL1"
        numlin.Name = "numlin"
        numlin.SortMode = DataGridViewColumnSortMode.NotSortable
        numlin.Visible = False
        ' 
        ' numord
        ' 
        numord.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        numord.DataPropertyName = "numord"
        numord.FillWeight = 4.133876F
        numord.HeaderText = "Nº"
        numord.Name = "numord"
        numord.ReadOnly = True
        numord.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' codart
        ' 
        codart.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        codart.DataPropertyName = "codart"
        codart.FillWeight = 6.200814F
        codart.HeaderText = "Código"
        codart.Name = "codart"
        codart.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' descrip
        ' 
        descrip.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        descrip.DataPropertyName = "descrip"
        descrip.FillWeight = 25F
        descrip.HeaderText = "Descripción de artículo"
        descrip.Name = "descrip"
        descrip.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' cajas
        ' 
        cajas.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        cajas.DataPropertyName = "cajas"
        cajas.FillWeight = 8.267752F
        cajas.HeaderText = "Cjs."
        cajas.Name = "cajas"
        cajas.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' unidades
        ' 
        unidades.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        unidades.DataPropertyName = "unidades"
        unidades.FillWeight = 8.267752F
        unidades.HeaderText = "Und."
        unidades.Name = "unidades"
        unidades.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' kilos
        ' 
        kilos.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        kilos.DataPropertyName = "kilos"
        DataGridViewCellStyle3.Format = "N3"
        DataGridViewCellStyle3.NullValue = Nothing
        kilos.DefaultCellStyle = DataGridViewCellStyle3
        kilos.FillWeight = 8.267752F
        kilos.HeaderText = "Kg."
        kilos.Name = "kilos"
        kilos.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' precio
        ' 
        precio.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        precio.DataPropertyName = "precio"
        DataGridViewCellStyle4.Format = "N3"
        precio.DefaultCellStyle = DataGridViewCellStyle4
        precio.FillWeight = 8.267752F
        precio.HeaderText = "Precio"
        precio.Name = "precio"
        precio.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' dtound
        ' 
        dtound.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        dtound.DataPropertyName = "dtound"
        DataGridViewCellStyle5.Format = "N3"
        dtound.DefaultCellStyle = DataGridViewCellStyle5
        dtound.FillWeight = 8.267752F
        dtound.HeaderText = "Dt. Un."
        dtound.Name = "dtound"
        dtound.SortMode = DataGridViewColumnSortMode.NotSortable
        dtound.Width = 44
        ' 
        ' dtopor
        ' 
        dtopor.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        dtopor.DataPropertyName = "dtopor"
        DataGridViewCellStyle6.Format = "N3"
        dtopor.DefaultCellStyle = DataGridViewCellStyle6
        dtopor.FillWeight = 4.133876F
        dtopor.HeaderText = "% Dt."
        dtopor.Name = "dtopor"
        dtopor.SortMode = DataGridViewColumnSortMode.NotSortable
        dtopor.Width = 37
        ' 
        ' prcneto
        ' 
        prcneto.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        prcneto.DataPropertyName = "prcneto"
        DataGridViewCellStyle7.Format = "N3"
        prcneto.DefaultCellStyle = DataGridViewCellStyle7
        prcneto.FillWeight = 8.267752F
        prcneto.HeaderText = "Prc. Neto"
        prcneto.Name = "prcneto"
        prcneto.SortMode = DataGridViewColumnSortMode.NotSortable
        prcneto.Width = 55
        ' 
        ' importe
        ' 
        importe.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        importe.DataPropertyName = "importe"
        importe.HeaderText = "Importe"
        importe.Name = "importe"
        importe.SortMode = DataGridViewColumnSortMode.NotSortable
        importe.Visible = False
        ' 
        ' tipiva
        ' 
        tipiva.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        tipiva.DataPropertyName = "tipiva"
        tipiva.FillWeight = 3.100407F
        tipiva.HeaderText = "TI"
        tipiva.Name = "tipiva"
        tipiva.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' cerrado
        ' 
        cerrado.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        cerrado.DataPropertyName = "cerrado"
        cerrado.FillWeight = 3.100407F
        cerrado.HeaderText = "C"
        cerrado.Name = "cerrado"
        cerrado.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' tipprec
        ' 
        tipprec.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        tipprec.DataPropertyName = "tipprec"
        tipprec.FillWeight = 3.100407F
        tipprec.HeaderText = "TP"
        tipprec.Name = "tipprec"
        tipprec.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' observac
        ' 
        observac.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        observac.DataPropertyName = "observac"
        observac.FillWeight = 25F
        observac.HeaderText = "Observaciones"
        observac.Name = "observac"
        observac.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' undcaj
        ' 
        undcaj.DataPropertyName = "undcaj"
        undcaj.HeaderText = "undcaj"
        undcaj.Name = "undcaj"
        undcaj.Visible = False
        ' 
        ' kilcaj
        ' 
        kilcaj.DataPropertyName = "kilcaj"
        kilcaj.HeaderText = "kilcaj"
        kilcaj.Name = "kilcaj"
        kilcaj.Visible = False
        ' 
        ' kilund
        ' 
        kilund.DataPropertyName = "kilund"
        kilund.HeaderText = "kilund"
        kilund.Name = "kilund"
        kilund.Visible = False
        ' 
        ' impesp
        ' 
        impesp.DataPropertyName = "impesp"
        impesp.HeaderText = "impesp"
        impesp.Name = "impesp"
        impesp.Visible = False
        ' 
        ' tipalm
        ' 
        tipalm.DataPropertyName = "tipalm"
        tipalm.HeaderText = "tipalm"
        tipalm.Name = "tipalm"
        tipalm.Visible = False
        ' 
        ' campo_c
        ' 
        campo_c.DataPropertyName = "campo_c"
        campo_c.HeaderText = "campo_c"
        campo_c.Name = "campo_c"
        campo_c.Visible = False
        ' 
        ' campo_u
        ' 
        campo_u.DataPropertyName = "campo_u"
        campo_u.HeaderText = "campo_u"
        campo_u.Name = "campo_u"
        campo_u.Visible = False
        ' 
        ' campo_k
        ' 
        campo_k.DataPropertyName = "campo_k"
        campo_k.HeaderText = "campo_k"
        campo_k.Name = "campo_k"
        campo_k.Visible = False
        ' 
        ' lote_tr
        ' 
        lote_tr.DataPropertyName = "lote_tr"
        lote_tr.HeaderText = "lote_tr"
        lote_tr.Name = "lote_tr"
        lote_tr.Visible = False
        ' 
        ' fchcad_tr
        ' 
        fchcad_tr.DataPropertyName = "fchcad_tr"
        fchcad_tr.HeaderText = "fchcad_tr"
        fchcad_tr.Name = "fchcad_tr"
        fchcad_tr.Visible = False
        ' 
        ' codtraz_tr
        ' 
        codtraz_tr.DataPropertyName = "codtraz_tr"
        codtraz_tr.HeaderText = "codtraz_tr"
        codtraz_tr.Name = "codtraz_tr"
        codtraz_tr.Visible = False
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Dock = DockStyle.Top
        Label7.Location = New Point(0, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(0, 16)
        Label7.TabIndex = 1
        ' 
        ' dgPres
        ' 
        dgPres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgPres.BackgroundColor = Color.AliceBlue
        dgPres.ColumnHeadersHeight = 24
        dgPres.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgPres.Columns.AddRange(New DataGridViewColumn() {numlin1, numlin2, codartorig, nomartorig, presprod, nompresprod, sala, nomsala, observacPres})
        dgPres.Dock = DockStyle.Fill
        dgPres.Location = New Point(0, 16)
        dgPres.Name = "dgPres"
        dgPres.RowHeadersVisible = False
        dgPres.Size = New Size(1004, 59)
        dgPres.TabIndex = 1
        ' 
        ' numlin1
        ' 
        numlin1.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        numlin1.DataPropertyName = "numlin1"
        numlin1.HeaderText = "NL1"
        numlin1.Name = "numlin1"
        numlin1.Visible = False
        ' 
        ' numlin2
        ' 
        numlin2.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        numlin2.DataPropertyName = "numlin2"
        numlin2.HeaderText = "NL2"
        numlin2.Name = "numlin2"
        numlin2.Visible = False
        ' 
        ' codartorig
        ' 
        codartorig.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        codartorig.DataPropertyName = "codartorig"
        codartorig.HeaderText = "Cdg."
        codartorig.Name = "codartorig"
        codartorig.Width = 57
        ' 
        ' nomartorig
        ' 
        nomartorig.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        nomartorig.DataPropertyName = "nomartorig"
        nomartorig.FillWeight = 90F
        nomartorig.HeaderText = "Artículo origen"
        nomartorig.Name = "nomartorig"
        nomartorig.ReadOnly = True
        ' 
        ' presprod
        ' 
        presprod.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        presprod.DataPropertyName = "presprod"
        presprod.HeaderText = "Cdg."
        presprod.Name = "presprod"
        presprod.Width = 57
        ' 
        ' nompresprod
        ' 
        nompresprod.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        nompresprod.DataPropertyName = "nompresprod"
        nompresprod.FillWeight = 110F
        nompresprod.HeaderText = "Presentación / Manipulación"
        nompresprod.Name = "nompresprod"
        nompresprod.ReadOnly = True
        ' 
        ' sala
        ' 
        sala.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        sala.DataPropertyName = "sala"
        sala.HeaderText = "Cdg."
        sala.Name = "sala"
        sala.Width = 57
        ' 
        ' nomsala
        ' 
        nomsala.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        nomsala.DataPropertyName = "nomsala"
        nomsala.FillWeight = 70F
        nomsala.HeaderText = "Sala"
        nomsala.Name = "nomsala"
        nomsala.ReadOnly = True
        ' 
        ' observacPres
        ' 
        observacPres.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        observacPres.DataPropertyName = "observac"
        observacPres.FillWeight = 150F
        observacPres.HeaderText = "Observaciones"
        observacPres.Name = "observacPres"
        ' 
        ' lbl
        ' 
        lbl.Dock = DockStyle.Top
        lbl.Font = New Font("Gadugi", 8.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl.ForeColor = Color.RoyalBlue
        lbl.Location = New Point(0, 0)
        lbl.Margin = New Padding(3, 0, 3, 5)
        lbl.Name = "lbl"
        lbl.Size = New Size(1004, 16)
        lbl.TabIndex = 3
        lbl.Text = "PRESENTACION / MANIPULACION"
        lbl.TextAlign = ContentAlignment.TopCenter
        ' 
        ' SplitContainer4
        ' 
        SplitContainer4.Dock = DockStyle.Fill
        SplitContainer4.Location = New Point(0, 0)
        SplitContainer4.Name = "SplitContainer4"
        SplitContainer4.Orientation = Orientation.Horizontal
        ' 
        ' SplitContainer4.Panel1
        ' 
        SplitContainer4.Panel1.Controls.Add(dgUltVenArt)
        SplitContainer4.Panel1.Controls.Add(lblUltVenArt)
        ' 
        ' SplitContainer4.Panel2
        ' 
        SplitContainer4.Panel2.Controls.Add(dgUltVenCli)
        SplitContainer4.Panel2.Controls.Add(lblUltVen)
        SplitContainer4.Size = New Size(1004, 251)
        SplitContainer4.SplitterDistance = 123
        SplitContainer4.TabIndex = 1
        ' 
        ' dgUltVenArt
        ' 
        dgUltVenArt.AllowUserToDeleteRows = False
        dgUltVenArt.BackgroundColor = Color.AliceBlue
        dgUltVenArt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgUltVenArt.Columns.AddRange(New DataGridViewColumn() {fechaVA, dto1VA, dto2AV, dto3AV, cajasAV, unidadesAV, kilosAV, precioAV, dtoundAV, dtoporAV, importeAV, tipprecAV, prnetoAV, loteAV, fchcadAV, codfacAV, codalbAV, numordAV})
        dgUltVenArt.Dock = DockStyle.Fill
        dgUltVenArt.Location = New Point(0, 16)
        dgUltVenArt.Name = "dgUltVenArt"
        dgUltVenArt.ReadOnly = True
        dgUltVenArt.RowHeadersVisible = False
        dgUltVenArt.Size = New Size(1004, 107)
        dgUltVenArt.TabIndex = 1
        ' 
        ' fechaVA
        ' 
        fechaVA.DataPropertyName = "fecha"
        DataGridViewCellStyle9.Format = "d"
        DataGridViewCellStyle9.NullValue = Nothing
        fechaVA.DefaultCellStyle = DataGridViewCellStyle9
        fechaVA.HeaderText = "Fecha"
        fechaVA.Name = "fechaVA"
        fechaVA.ReadOnly = True
        ' 
        ' dto1VA
        ' 
        dto1VA.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        dto1VA.DataPropertyName = "dto1"
        dto1VA.HeaderText = "% Dt1"
        dto1VA.Name = "dto1VA"
        dto1VA.ReadOnly = True
        dto1VA.Width = 63
        ' 
        ' dto2AV
        ' 
        dto2AV.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        dto2AV.DataPropertyName = "dto2"
        dto2AV.HeaderText = "% Dt2"
        dto2AV.Name = "dto2AV"
        dto2AV.ReadOnly = True
        dto2AV.Width = 63
        ' 
        ' dto3AV
        ' 
        dto3AV.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        dto3AV.DataPropertyName = "dto3"
        dto3AV.HeaderText = "% Dt3"
        dto3AV.Name = "dto3AV"
        dto3AV.ReadOnly = True
        dto3AV.Width = 63
        ' 
        ' cajasAV
        ' 
        cajasAV.DataPropertyName = "cajas"
        cajasAV.HeaderText = "Cjs."
        cajasAV.Name = "cajasAV"
        cajasAV.ReadOnly = True
        ' 
        ' unidadesAV
        ' 
        unidadesAV.DataPropertyName = "unidades"
        unidadesAV.HeaderText = "Und."
        unidadesAV.Name = "unidadesAV"
        unidadesAV.ReadOnly = True
        ' 
        ' kilosAV
        ' 
        kilosAV.DataPropertyName = "kilos"
        kilosAV.HeaderText = "Kg."
        kilosAV.Name = "kilosAV"
        kilosAV.ReadOnly = True
        ' 
        ' precioAV
        ' 
        precioAV.DataPropertyName = "precio"
        precioAV.HeaderText = "Precio"
        precioAV.Name = "precioAV"
        precioAV.ReadOnly = True
        ' 
        ' dtoundAV
        ' 
        dtoundAV.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        dtoundAV.DataPropertyName = "dtound"
        dtoundAV.HeaderText = "Dt. Und."
        dtoundAV.Name = "dtoundAV"
        dtoundAV.ReadOnly = True
        dtoundAV.Width = 75
        ' 
        ' dtoporAV
        ' 
        dtoporAV.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        dtoporAV.DataPropertyName = "dtopor"
        dtoporAV.HeaderText = "% Dt."
        dtoporAV.Name = "dtoporAV"
        dtoporAV.ReadOnly = True
        dtoporAV.Width = 60
        ' 
        ' importeAV
        ' 
        importeAV.DataPropertyName = "importe"
        importeAV.HeaderText = "Importe"
        importeAV.Name = "importeAV"
        importeAV.ReadOnly = True
        ' 
        ' tipprecAV
        ' 
        tipprecAV.DataPropertyName = "tipprec"
        tipprecAV.HeaderText = "TP"
        tipprecAV.Name = "tipprecAV"
        tipprecAV.ReadOnly = True
        ' 
        ' prnetoAV
        ' 
        prnetoAV.DataPropertyName = "prneto"
        prnetoAV.HeaderText = "Prc. Neto"
        prnetoAV.Name = "prnetoAV"
        prnetoAV.ReadOnly = True
        ' 
        ' loteAV
        ' 
        loteAV.DataPropertyName = "lote"
        loteAV.HeaderText = "LOTE"
        loteAV.Name = "loteAV"
        loteAV.ReadOnly = True
        ' 
        ' fchcadAV
        ' 
        fchcadAV.DataPropertyName = "fchcad"
        DataGridViewCellStyle10.Format = "d"
        DataGridViewCellStyle10.NullValue = Nothing
        fchcadAV.DefaultCellStyle = DataGridViewCellStyle10
        fchcadAV.HeaderText = "Caducidad"
        fchcadAV.Name = "fchcadAV"
        fchcadAV.ReadOnly = True
        ' 
        ' codfacAV
        ' 
        codfacAV.DataPropertyName = "codfac"
        codfacAV.HeaderText = "Cdg. Fac."
        codfacAV.Name = "codfacAV"
        codfacAV.ReadOnly = True
        ' 
        ' codalbAV
        ' 
        codalbAV.DataPropertyName = "codalb"
        codalbAV.HeaderText = "Cdg. Alb."
        codalbAV.Name = "codalbAV"
        codalbAV.ReadOnly = True
        ' 
        ' numordAV
        ' 
        numordAV.DataPropertyName = "numord"
        numordAV.HeaderText = "Nº"
        numordAV.Name = "numordAV"
        numordAV.ReadOnly = True
        ' 
        ' lblUltVenArt
        ' 
        lblUltVenArt.Dock = DockStyle.Top
        lblUltVenArt.Font = New Font("Gadugi", 8.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblUltVenArt.ForeColor = Color.RoyalBlue
        lblUltVenArt.Location = New Point(0, 0)
        lblUltVenArt.Margin = New Padding(3, 0, 3, 5)
        lblUltVenArt.Name = "lblUltVenArt"
        lblUltVenArt.Size = New Size(1004, 16)
        lblUltVenArt.TabIndex = 3
        lblUltVenArt.Text = "ULTIMAS VENTAS DEL CLIENTE / ARTICULO"
        lblUltVenArt.TextAlign = ContentAlignment.TopCenter
        ' 
        ' dgUltVenCli
        ' 
        dgUltVenCli.AllowUserToDeleteRows = False
        dgUltVenCli.BackgroundColor = Color.AliceBlue
        dgUltVenCli.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgUltVenCli.Columns.AddRange(New DataGridViewColumn() {fechaVC, dto1VC, dto2VC, dto3VC, codVC, descripVC, cajasVC, unidadesVC, kilosVC, precioVC, dtoundVC, dtoporVC, importeVC, tipprecVC, prnetoVC, loteVC, fchcadVC, codfacVC, codalbVC, numordVC})
        dgUltVenCli.Dock = DockStyle.Fill
        dgUltVenCli.Location = New Point(0, 16)
        dgUltVenCli.Name = "dgUltVenCli"
        dgUltVenCli.ReadOnly = True
        dgUltVenCli.RowHeadersVisible = False
        dgUltVenCli.Size = New Size(1004, 108)
        dgUltVenCli.TabIndex = 1
        ' 
        ' fechaVC
        ' 
        fechaVC.DataPropertyName = "fecha"
        DataGridViewCellStyle11.Format = "d"
        DataGridViewCellStyle11.NullValue = Nothing
        fechaVC.DefaultCellStyle = DataGridViewCellStyle11
        fechaVC.HeaderText = "Fecha"
        fechaVC.Name = "fechaVC"
        fechaVC.ReadOnly = True
        ' 
        ' dto1VC
        ' 
        dto1VC.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        dto1VC.DataPropertyName = "dto1"
        dto1VC.HeaderText = "% Dt1"
        dto1VC.Name = "dto1VC"
        dto1VC.ReadOnly = True
        dto1VC.Width = 59
        ' 
        ' dto2VC
        ' 
        dto2VC.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        dto2VC.DataPropertyName = "dto2"
        dto2VC.HeaderText = "% Dt2"
        dto2VC.Name = "dto2VC"
        dto2VC.ReadOnly = True
        dto2VC.Width = 59
        ' 
        ' dto3VC
        ' 
        dto3VC.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        dto3VC.DataPropertyName = "dto3"
        dto3VC.HeaderText = "% Dt3"
        dto3VC.Name = "dto3VC"
        dto3VC.ReadOnly = True
        dto3VC.Width = 59
        ' 
        ' codVC
        ' 
        codVC.DataPropertyName = "codart"
        codVC.HeaderText = "Código"
        codVC.Name = "codVC"
        codVC.ReadOnly = True
        ' 
        ' descripVC
        ' 
        descripVC.DataPropertyName = "descrip"
        descripVC.HeaderText = "Descripción artículo"
        descripVC.Name = "descripVC"
        descripVC.ReadOnly = True
        descripVC.Width = 300
        ' 
        ' cajasVC
        ' 
        cajasVC.DataPropertyName = "cajas"
        cajasVC.HeaderText = "Cjs."
        cajasVC.Name = "cajasVC"
        cajasVC.ReadOnly = True
        cajasVC.Width = 80
        ' 
        ' unidadesVC
        ' 
        unidadesVC.DataPropertyName = "unidades"
        unidadesVC.HeaderText = "Und."
        unidadesVC.Name = "unidadesVC"
        unidadesVC.ReadOnly = True
        unidadesVC.Width = 80
        ' 
        ' kilosVC
        ' 
        kilosVC.DataPropertyName = "kilos"
        kilosVC.HeaderText = "Kg."
        kilosVC.Name = "kilosVC"
        kilosVC.ReadOnly = True
        kilosVC.Width = 80
        ' 
        ' precioVC
        ' 
        precioVC.DataPropertyName = "precio"
        precioVC.HeaderText = "Precio"
        precioVC.Name = "precioVC"
        precioVC.ReadOnly = True
        precioVC.Width = 80
        ' 
        ' dtoundVC
        ' 
        dtoundVC.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        dtoundVC.DataPropertyName = "dtound"
        dtoundVC.HeaderText = "Dt. Und."
        dtoundVC.Name = "dtoundVC"
        dtoundVC.ReadOnly = True
        dtoundVC.Width = 70
        ' 
        ' dtoporVC
        ' 
        dtoporVC.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        dtoporVC.DataPropertyName = "dtopor"
        dtoporVC.HeaderText = "% Dt."
        dtoporVC.Name = "dtoporVC"
        dtoporVC.ReadOnly = True
        dtoporVC.Width = 56
        ' 
        ' importeVC
        ' 
        importeVC.DataPropertyName = "importe"
        importeVC.HeaderText = "Importe"
        importeVC.Name = "importeVC"
        importeVC.ReadOnly = True
        ' 
        ' tipprecVC
        ' 
        tipprecVC.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        tipprecVC.DataPropertyName = "tipprec"
        tipprecVC.HeaderText = "TP"
        tipprecVC.Name = "tipprecVC"
        tipprecVC.ReadOnly = True
        tipprecVC.Width = 46
        ' 
        ' prnetoVC
        ' 
        prnetoVC.DataPropertyName = "prneto"
        prnetoVC.HeaderText = "Prc. Neto"
        prnetoVC.Name = "prnetoVC"
        prnetoVC.ReadOnly = True
        ' 
        ' loteVC
        ' 
        loteVC.DataPropertyName = "lote"
        loteVC.HeaderText = "LOTE"
        loteVC.Name = "loteVC"
        loteVC.ReadOnly = True
        ' 
        ' fchcadVC
        ' 
        fchcadVC.DataPropertyName = "fchcad"
        DataGridViewCellStyle12.Format = "d"
        DataGridViewCellStyle12.NullValue = Nothing
        fchcadVC.DefaultCellStyle = DataGridViewCellStyle12
        fchcadVC.HeaderText = "Caducidad"
        fchcadVC.Name = "fchcadVC"
        fchcadVC.ReadOnly = True
        ' 
        ' codfacVC
        ' 
        codfacVC.DataPropertyName = "codfac"
        codfacVC.HeaderText = "Cdg. Fac."
        codfacVC.Name = "codfacVC"
        codfacVC.ReadOnly = True
        ' 
        ' codalbVC
        ' 
        codalbVC.DataPropertyName = "codalb"
        codalbVC.HeaderText = "Cdg. Alb."
        codalbVC.Name = "codalbVC"
        codalbVC.ReadOnly = True
        ' 
        ' numordVC
        ' 
        numordVC.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        numordVC.DataPropertyName = "numord"
        numordVC.HeaderText = "Nº"
        numordVC.Name = "numordVC"
        numordVC.ReadOnly = True
        numordVC.Width = 46
        ' 
        ' lblUltVen
        ' 
        lblUltVen.Dock = DockStyle.Top
        lblUltVen.Font = New Font("Gadugi", 8.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblUltVen.ForeColor = Color.RoyalBlue
        lblUltVen.Location = New Point(0, 0)
        lblUltVen.Margin = New Padding(3, 0, 3, 5)
        lblUltVen.Name = "lblUltVen"
        lblUltVen.Size = New Size(1004, 16)
        lblUltVen.TabIndex = 3
        lblUltVen.Text = "ULTIMAS VENTAS"
        lblUltVen.TextAlign = ContentAlignment.TopCenter
        ' 
        ' SplitContainer5
        ' 
        SplitContainer5.Dock = DockStyle.Fill
        SplitContainer5.Location = New Point(0, 0)
        SplitContainer5.Name = "SplitContainer5"
        SplitContainer5.Orientation = Orientation.Horizontal
        ' 
        ' SplitContainer5.Panel1
        ' 
        SplitContainer5.Panel1.Controls.Add(SplitContainer6)
        ' 
        ' SplitContainer5.Panel2
        ' 
        SplitContainer5.Panel2.Controls.Add(gpbRiesgo)
        SplitContainer5.Panel2.Controls.Add(GroupBox7)
        SplitContainer5.Size = New Size(646, 682)
        SplitContainer5.SplitterDistance = 407
        SplitContainer5.TabIndex = 0
        ' 
        ' SplitContainer6
        ' 
        SplitContainer6.Dock = DockStyle.Fill
        SplitContainer6.Location = New Point(0, 0)
        SplitContainer6.Name = "SplitContainer6"
        SplitContainer6.Orientation = Orientation.Horizontal
        ' 
        ' SplitContainer6.Panel1
        ' 
        SplitContainer6.Panel1.Controls.Add(dgArtServ)
        SplitContainer6.Panel1.Controls.Add(lblArtServ)
        ' 
        ' SplitContainer6.Panel2
        ' 
        SplitContainer6.Panel2.Controls.Add(dgConAcum)
        SplitContainer6.Panel2.Controls.Add(lblConAcum)
        SplitContainer6.Size = New Size(646, 407)
        SplitContainer6.SplitterDistance = 94
        SplitContainer6.TabIndex = 0
        ' 
        ' dgArtServ
        ' 
        dgArtServ.BackgroundColor = Color.AliceBlue
        dgArtServ.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgArtServ.Columns.AddRange(New DataGridViewColumn() {numlin2AS, fecha, cajasAS, unidadesAS, kilosAS, codfac, codalb, nlalb})
        dgArtServ.Dock = DockStyle.Top
        dgArtServ.Location = New Point(0, 16)
        dgArtServ.Name = "dgArtServ"
        dgArtServ.ReadOnly = True
        dgArtServ.RowHeadersVisible = False
        dgArtServ.Size = New Size(646, 80)
        dgArtServ.TabIndex = 1
        ' 
        ' numlin2AS
        ' 
        numlin2AS.DataPropertyName = "numlin2"
        numlin2AS.FillWeight = 74.65008F
        numlin2AS.HeaderText = "NºL"
        numlin2AS.Name = "numlin2AS"
        numlin2AS.ReadOnly = True
        numlin2AS.Width = 60
        ' 
        ' fecha
        ' 
        fecha.DataPropertyName = "fecha"
        DataGridViewCellStyle13.Format = "d"
        DataGridViewCellStyle13.NullValue = Nothing
        fecha.DefaultCellStyle = DataGridViewCellStyle13
        fecha.FillWeight = 103.474854F
        fecha.HeaderText = "Fecha"
        fecha.Name = "fecha"
        fecha.ReadOnly = True
        fecha.Width = 83
        ' 
        ' cajasAS
        ' 
        cajasAS.DataPropertyName = "cajas"
        cajasAS.FillWeight = 90.85123F
        cajasAS.HeaderText = "Cajas"
        cajasAS.Name = "cajasAS"
        cajasAS.ReadOnly = True
        cajasAS.Width = 73
        ' 
        ' unidadesAS
        ' 
        unidadesAS.DataPropertyName = "unidades"
        unidadesAS.FillWeight = 92.53623F
        unidadesAS.HeaderText = "Unidades"
        unidadesAS.Name = "unidadesAS"
        unidadesAS.ReadOnly = True
        unidadesAS.Width = 75
        ' 
        ' kilosAS
        ' 
        kilosAS.DataPropertyName = "kilosAS"
        kilosAS.FillWeight = 94.03779F
        kilosAS.HeaderText = "Kilos"
        kilosAS.Name = "kilosAS"
        kilosAS.ReadOnly = True
        kilosAS.Width = 75
        ' 
        ' codfac
        ' 
        codfac.DataPropertyName = "codfac"
        codfac.FillWeight = 136.251251F
        codfac.HeaderText = "Cdg. Fac."
        codfac.Name = "codfac"
        codfac.ReadOnly = True
        codfac.Width = 110
        ' 
        ' codalb
        ' 
        codalb.DataPropertyName = "codalb"
        codalb.FillWeight = 131.597763F
        codalb.HeaderText = "Cdg. Alb."
        codalb.Name = "codalb"
        codalb.ReadOnly = True
        codalb.Width = 105
        ' 
        ' nlalb
        ' 
        nlalb.DataPropertyName = "nlalb"
        nlalb.FillWeight = 76.60078F
        nlalb.HeaderText = "NºL"
        nlalb.Name = "nlalb"
        nlalb.ReadOnly = True
        nlalb.Width = 62
        ' 
        ' lblArtServ
        ' 
        lblArtServ.Dock = DockStyle.Top
        lblArtServ.Font = New Font("Gadugi", 8.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblArtServ.ForeColor = Color.RoyalBlue
        lblArtServ.Location = New Point(0, 0)
        lblArtServ.Name = "lblArtServ"
        lblArtServ.Size = New Size(646, 16)
        lblArtServ.TabIndex = 3
        lblArtServ.Text = "ARTICULOS SERVIDOS"
        lblArtServ.TextAlign = ContentAlignment.TopCenter
        ' 
        ' dgConAcum
        ' 
        dgConAcum.AllowUserToDeleteRows = False
        dgConAcum.BackgroundColor = Color.AliceBlue
        dgConAcum.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgConAcum.Columns.AddRange(New DataGridViewColumn() {codartCon, descripCon, cajasCon, unidadesCon, kilosCon, tipprecCon, prmedioCon, importeCon})
        dgConAcum.Dock = DockStyle.Top
        dgConAcum.Location = New Point(0, 16)
        dgConAcum.Name = "dgConAcum"
        dgConAcum.ReadOnly = True
        dgConAcum.RowHeadersVisible = False
        dgConAcum.Size = New Size(646, 288)
        dgConAcum.TabIndex = 1
        ' 
        ' codartCon
        ' 
        codartCon.DataPropertyName = "codart"
        codartCon.FillWeight = 73.71695F
        codartCon.HeaderText = "Código"
        codartCon.Name = "codartCon"
        codartCon.ReadOnly = True
        codartCon.Width = 60
        ' 
        ' descripCon
        ' 
        descripCon.DataPropertyName = "descrip"
        descripCon.FillWeight = 204.194321F
        descripCon.HeaderText = "Descripción de artículo"
        descripCon.Name = "descripCon"
        descripCon.ReadOnly = True
        descripCon.Width = 250
        ' 
        ' cajasCon
        ' 
        cajasCon.DataPropertyName = "cajas"
        cajasCon.FillWeight = 78.46258F
        cajasCon.HeaderText = "Cajas"
        cajasCon.Name = "cajasCon"
        cajasCon.ReadOnly = True
        cajasCon.Width = 64
        ' 
        ' unidadesCon
        ' 
        unidadesCon.DataPropertyName = "unidades"
        unidadesCon.FillWeight = 81.2778549F
        unidadesCon.HeaderText = "Unidades"
        unidadesCon.Name = "unidadesCon"
        unidadesCon.ReadOnly = True
        unidadesCon.Width = 66
        ' 
        ' kilosCon
        ' 
        kilosCon.DataPropertyName = "kilos"
        kilosCon.FillWeight = 83.78667F
        kilosCon.HeaderText = "Kilos"
        kilosCon.Name = "kilosCon"
        kilosCon.ReadOnly = True
        kilosCon.Width = 68
        ' 
        ' tipprecCon
        ' 
        tipprecCon.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        tipprecCon.DataPropertyName = "tipprec"
        tipprecCon.FillWeight = 49.1556358F
        tipprecCon.HeaderText = "TP"
        tipprecCon.Name = "tipprecCon"
        tipprecCon.ReadOnly = True
        tipprecCon.Width = 46
        ' 
        ' prmedioCon
        ' 
        prmedioCon.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        prmedioCon.DataPropertyName = "prmedioCon"
        prmedioCon.FillWeight = 131.46875F
        prmedioCon.HeaderText = "Prc. Medio"
        prmedioCon.Name = "prmedioCon"
        prmedioCon.ReadOnly = True
        prmedioCon.Width = 82
        ' 
        ' importeCon
        ' 
        importeCon.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader
        importeCon.DataPropertyName = "importe"
        importeCon.FillWeight = 87.9372F
        importeCon.HeaderText = "Importe"
        importeCon.Name = "importeCon"
        importeCon.ReadOnly = True
        importeCon.Width = 74
        ' 
        ' lblConAcum
        ' 
        lblConAcum.Dock = DockStyle.Top
        lblConAcum.Font = New Font("Gadugi", 8.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblConAcum.ForeColor = Color.RoyalBlue
        lblConAcum.Location = New Point(0, 0)
        lblConAcum.Name = "lblConAcum"
        lblConAcum.Size = New Size(646, 16)
        lblConAcum.TabIndex = 2
        lblConAcum.TextAlign = ContentAlignment.TopCenter
        ' 
        ' gpbRiesgo
        ' 
        gpbRiesgo.Controls.Add(txtRiConc)
        gpbRiesgo.Controls.Add(txtRiExce)
        gpbRiesgo.Controls.Add(lblCobPdt)
        gpbRiesgo.Controls.Add(lblImpag)
        gpbRiesgo.Controls.Add(lblCobCart)
        gpbRiesgo.Controls.Add(lblRem)
        gpbRiesgo.Controls.Add(lblRiConc)
        gpbRiesgo.Controls.Add(Label8)
        gpbRiesgo.Controls.Add(lblTot)
        gpbRiesgo.Controls.Add(lblRiAlb)
        gpbRiesgo.Controls.Add(txtRiImpag)
        gpbRiesgo.Controls.Add(txtRiCobCart)
        gpbRiesgo.Controls.Add(txtRiTot)
        gpbRiesgo.Controls.Add(txtRiRem)
        gpbRiesgo.Controls.Add(txtRiCobPte)
        gpbRiesgo.Controls.Add(txtRiAlb)
        gpbRiesgo.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gpbRiesgo.ForeColor = Color.RoyalBlue
        gpbRiesgo.Location = New Point(312, 9)
        gpbRiesgo.Name = "gpbRiesgo"
        gpbRiesgo.Size = New Size(320, 162)
        gpbRiesgo.TabIndex = 75
        gpbRiesgo.TabStop = False
        gpbRiesgo.Text = "Riesgo"
        ' 
        ' txtRiConc
        ' 
        txtRiConc.BackColor = Color.Honeydew
        txtRiConc.BorderStyle = BorderStyle.FixedSingle
        txtRiConc.Font = New Font("Gadugi", 8.25F)
        txtRiConc.Location = New Point(240, 124)
        txtRiConc.Name = "txtRiConc"
        txtRiConc.Size = New Size(70, 22)
        txtRiConc.TabIndex = 73
        txtRiConc.TextAlign = HorizontalAlignment.Right
        ' 
        ' txtRiExce
        ' 
        txtRiExce.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        txtRiExce.BorderStyle = BorderStyle.FixedSingle
        txtRiExce.Font = New Font("Gadugi", 8.25F)
        txtRiExce.ForeColor = Color.Black
        txtRiExce.Location = New Point(240, 124)
        txtRiExce.Name = "txtRiExce"
        txtRiExce.Size = New Size(70, 22)
        txtRiExce.TabIndex = 74
        txtRiExce.TextAlign = HorizontalAlignment.Right
        txtRiExce.Visible = False
        ' 
        ' lblCobPdt
        ' 
        lblCobPdt.AutoSize = True
        lblCobPdt.Font = New Font("Gadugi", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblCobPdt.ForeColor = Color.RoyalBlue
        lblCobPdt.Location = New Point(8, 60)
        lblCobPdt.Name = "lblCobPdt"
        lblCobPdt.Size = New Size(67, 16)
        lblCobPdt.TabIndex = 72
        lblCobPdt.Text = "Cob. Pdte."
        ' 
        ' lblImpag
        ' 
        lblImpag.AutoSize = True
        lblImpag.Font = New Font("Gadugi", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblImpag.ForeColor = Color.RoyalBlue
        lblImpag.Location = New Point(8, 30)
        lblImpag.Name = "lblImpag"
        lblImpag.Size = New Size(73, 16)
        lblImpag.TabIndex = 71
        lblImpag.Text = "Impagados"
        ' 
        ' lblCobCart
        ' 
        lblCobCart.AutoSize = True
        lblCobCart.Font = New Font("Gadugi", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblCobCart.ForeColor = Color.RoyalBlue
        lblCobCart.Location = New Point(172, 30)
        lblCobCart.Name = "lblCobCart"
        lblCobCart.Size = New Size(65, 16)
        lblCobCart.TabIndex = 70
        lblCobCart.Text = "Cob. Cart."
        ' 
        ' lblRem
        ' 
        lblRem.AutoSize = True
        lblRem.Font = New Font("Gadugi", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblRem.ForeColor = Color.RoyalBlue
        lblRem.Location = New Point(172, 90)
        lblRem.Name = "lblRem"
        lblRem.Size = New Size(59, 16)
        lblRem.TabIndex = 69
        lblRem.Text = "Remesas"
        ' 
        ' lblRiConc
        ' 
        lblRiConc.AutoSize = True
        lblRiConc.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblRiConc.ForeColor = Color.RoyalBlue
        lblRiConc.Location = New Point(120, 127)
        lblRiConc.Name = "lblRiConc"
        lblRiConc.Size = New Size(116, 17)
        lblRiConc.TabIndex = 68
        lblRiConc.Text = "Riesgo concedido"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.RoyalBlue
        Label8.Location = New Point(172, 128)
        Label8.Name = "Label8"
        Label8.Size = New Size(63, 17)
        Label8.TabIndex = 67
        Label8.Text = "Excedido"
        Label8.Visible = False
        ' 
        ' lblTot
        ' 
        lblTot.AutoSize = True
        lblTot.Font = New Font("Gadugi", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTot.ForeColor = Color.RoyalBlue
        lblTot.Location = New Point(172, 60)
        lblTot.Name = "lblTot"
        lblTot.Size = New Size(45, 16)
        lblTot.TabIndex = 66
        lblTot.Text = "TOTAL"
        ' 
        ' lblRiAlb
        ' 
        lblRiAlb.AutoSize = True
        lblRiAlb.Font = New Font("Gadugi", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblRiAlb.ForeColor = Color.RoyalBlue
        lblRiAlb.Location = New Point(8, 90)
        lblRiAlb.Name = "lblRiAlb"
        lblRiAlb.Size = New Size(65, 16)
        lblRiAlb.TabIndex = 65
        lblRiAlb.Text = "Albaranes"
        ' 
        ' txtRiImpag
        ' 
        txtRiImpag.BackColor = Color.LemonChiffon
        txtRiImpag.BorderStyle = BorderStyle.FixedSingle
        txtRiImpag.Font = New Font("Gadugi", 8.25F)
        txtRiImpag.Location = New Point(88, 27)
        txtRiImpag.Name = "txtRiImpag"
        txtRiImpag.Size = New Size(70, 22)
        txtRiImpag.TabIndex = 64
        txtRiImpag.TextAlign = HorizontalAlignment.Right
        ' 
        ' txtRiCobCart
        ' 
        txtRiCobCart.BackColor = Color.LemonChiffon
        txtRiCobCart.BorderStyle = BorderStyle.FixedSingle
        txtRiCobCart.Font = New Font("Gadugi", 8.25F)
        txtRiCobCart.Location = New Point(240, 27)
        txtRiCobCart.Name = "txtRiCobCart"
        txtRiCobCart.Size = New Size(70, 22)
        txtRiCobCart.TabIndex = 63
        txtRiCobCart.TextAlign = HorizontalAlignment.Right
        ' 
        ' txtRiTot
        ' 
        txtRiTot.BackColor = Color.LemonChiffon
        txtRiTot.BorderStyle = BorderStyle.FixedSingle
        txtRiTot.Font = New Font("Gadugi", 8.25F)
        txtRiTot.ForeColor = Color.Red
        txtRiTot.Location = New Point(240, 57)
        txtRiTot.Name = "txtRiTot"
        txtRiTot.Size = New Size(70, 22)
        txtRiTot.TabIndex = 62
        txtRiTot.TextAlign = HorizontalAlignment.Right
        ' 
        ' txtRiRem
        ' 
        txtRiRem.BackColor = Color.LemonChiffon
        txtRiRem.BorderStyle = BorderStyle.FixedSingle
        txtRiRem.Font = New Font("Gadugi", 8.25F)
        txtRiRem.Location = New Point(240, 86)
        txtRiRem.Name = "txtRiRem"
        txtRiRem.Size = New Size(70, 22)
        txtRiRem.TabIndex = 61
        txtRiRem.TextAlign = HorizontalAlignment.Right
        ' 
        ' txtRiCobPte
        ' 
        txtRiCobPte.BackColor = Color.LemonChiffon
        txtRiCobPte.BorderStyle = BorderStyle.FixedSingle
        txtRiCobPte.Font = New Font("Gadugi", 8.25F)
        txtRiCobPte.Location = New Point(88, 57)
        txtRiCobPte.Name = "txtRiCobPte"
        txtRiCobPte.Size = New Size(70, 22)
        txtRiCobPte.TabIndex = 60
        txtRiCobPte.TextAlign = HorizontalAlignment.Right
        ' 
        ' txtRiAlb
        ' 
        txtRiAlb.BackColor = Color.LemonChiffon
        txtRiAlb.BorderStyle = BorderStyle.FixedSingle
        txtRiAlb.Font = New Font("Gadugi", 8.25F)
        txtRiAlb.Location = New Point(88, 86)
        txtRiAlb.Name = "txtRiAlb"
        txtRiAlb.Size = New Size(70, 22)
        txtRiAlb.TabIndex = 59
        txtRiAlb.TextAlign = HorizontalAlignment.Right
        ' 
        ' GroupBox7
        ' 
        GroupBox7.Controls.Add(Label57)
        GroupBox7.Controls.Add(Label56)
        GroupBox7.Controls.Add(Label55)
        GroupBox7.Controls.Add(Label54)
        GroupBox7.Controls.Add(Button4)
        GroupBox7.Controls.Add(txtPrVenMedM)
        GroupBox7.Controls.Add(txtPrVenMedR)
        GroupBox7.Controls.Add(txtPrVenMedA)
        GroupBox7.Controls.Add(Label49)
        GroupBox7.Controls.Add(Label50)
        GroupBox7.Controls.Add(Label51)
        GroupBox7.Controls.Add(txtPrCosMedM)
        GroupBox7.Controls.Add(txtPrCosMedR)
        GroupBox7.Controls.Add(txtPrCosMedA)
        GroupBox7.Controls.Add(txtPrCosTransM)
        GroupBox7.Controls.Add(txtPrCosTransR)
        GroupBox7.Controls.Add(txtPrCosTransA)
        GroupBox7.Controls.Add(txtPrCosEntM)
        GroupBox7.Controls.Add(txtPrCosEntR)
        GroupBox7.Controls.Add(txtPrCosEntA)
        GroupBox7.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox7.ForeColor = Color.RoyalBlue
        GroupBox7.Location = New Point(16, 9)
        GroupBox7.Name = "GroupBox7"
        GroupBox7.Size = New Size(288, 249)
        GroupBox7.TabIndex = 74
        GroupBox7.TabStop = False
        GroupBox7.Text = "STOCK"
        ' 
        ' Label57
        ' 
        Label57.AutoSize = True
        Label57.Font = New Font("Gadugi", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label57.ForeColor = Color.RoyalBlue
        Label57.Location = New Point(8, 157)
        Label57.Name = "Label57"
        Label57.Size = New Size(36, 16)
        Label57.TabIndex = 699
        Label57.Text = "Total"
        ' 
        ' Label56
        ' 
        Label56.AutoSize = True
        Label56.Font = New Font("Gadugi", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label56.ForeColor = Color.RoyalBlue
        Label56.Location = New Point(8, 124)
        Label56.Name = "Label56"
        Label56.Size = New Size(53, 16)
        Label56.TabIndex = 698
        Label56.Text = "Pte. Ent."
        ' 
        ' Label55
        ' 
        Label55.AutoSize = True
        Label55.Font = New Font("Gadugi", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label55.ForeColor = Color.RoyalBlue
        Label55.Location = New Point(8, 91)
        Label55.Name = "Label55"
        Label55.Size = New Size(56, 16)
        Label55.TabIndex = 697
        Label55.Text = "Pte. Rec."
        ' 
        ' Label54
        ' 
        Label54.AutoSize = True
        Label54.Font = New Font("Gadugi", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label54.ForeColor = Color.RoyalBlue
        Label54.Location = New Point(8, 58)
        Label54.Name = "Label54"
        Label54.Size = New Size(42, 16)
        Label54.TabIndex = 696
        Label54.Text = "Actual"
        ' 
        ' Button4
        ' 
        Button4.FlatAppearance.BorderColor = Color.LightSteelBlue
        Button4.FlatAppearance.MouseOverBackColor = Color.Snow
        Button4.FlatStyle = FlatStyle.Flat
        Button4.Font = New Font("Gadugi", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button4.ForeColor = Color.RoyalBlue
        Button4.Location = New Point(16, 196)
        Button4.Margin = New Padding(1, 9, 1, 1)
        Button4.Name = "Button4"
        Button4.Size = New Size(256, 34)
        Button4.TabIndex = 695
        Button4.Text = "Ver stocks por almacén"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' txtPrVenMedM
        ' 
        txtPrVenMedM.BackColor = Color.Snow
        txtPrVenMedM.BorderStyle = BorderStyle.FixedSingle
        txtPrVenMedM.Font = New Font("Gadugi", 8.25F)
        txtPrVenMedM.ForeColor = SystemColors.WindowText
        txtPrVenMedM.Location = New Point(141, 153)
        txtPrVenMedM.Name = "txtPrVenMedM"
        txtPrVenMedM.Size = New Size(60, 27)
        txtPrVenMedM.TabIndex = 93
        txtPrVenMedM.TextAlign = ContentAlignment.TopRight
        ' 
        ' txtPrVenMedR
        ' 
        txtPrVenMedR.BackColor = Color.Snow
        txtPrVenMedR.BorderStyle = BorderStyle.FixedSingle
        txtPrVenMedR.Font = New Font("Gadugi", 8.25F)
        txtPrVenMedR.ForeColor = SystemColors.WindowText
        txtPrVenMedR.Location = New Point(72, 153)
        txtPrVenMedR.Name = "txtPrVenMedR"
        txtPrVenMedR.Size = New Size(60, 27)
        txtPrVenMedR.TabIndex = 92
        txtPrVenMedR.TextAlign = ContentAlignment.TopRight
        ' 
        ' txtPrVenMedA
        ' 
        txtPrVenMedA.BackColor = Color.Snow
        txtPrVenMedA.BorderStyle = BorderStyle.FixedSingle
        txtPrVenMedA.Font = New Font("Gadugi", 8.25F)
        txtPrVenMedA.ForeColor = SystemColors.WindowText
        txtPrVenMedA.Location = New Point(212, 153)
        txtPrVenMedA.Name = "txtPrVenMedA"
        txtPrVenMedA.Size = New Size(60, 27)
        txtPrVenMedA.TabIndex = 91
        txtPrVenMedA.TextAlign = ContentAlignment.TopRight
        ' 
        ' Label49
        ' 
        Label49.AutoSize = True
        Label49.Font = New Font("Gadugi", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label49.ForeColor = Color.RoyalBlue
        Label49.Location = New Point(85, 30)
        Label49.Name = "Label49"
        Label49.Size = New Size(53, 16)
        Label49.TabIndex = 90
        Label49.Text = "Semana"
        ' 
        ' Label50
        ' 
        Label50.AutoSize = True
        Label50.Font = New Font("Gadugi", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label50.ForeColor = Color.RoyalBlue
        Label50.Location = New Point(152, 30)
        Label50.Name = "Label50"
        Label50.Size = New Size(56, 16)
        Label50.TabIndex = 89
        Label50.Text = "Mensual"
        ' 
        ' Label51
        ' 
        Label51.AutoSize = True
        Label51.Font = New Font("Gadugi", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label51.ForeColor = Color.RoyalBlue
        Label51.Location = New Point(232, 30)
        Label51.Name = "Label51"
        Label51.Size = New Size(39, 16)
        Label51.TabIndex = 88
        Label51.Text = "Anual"
        ' 
        ' txtPrCosMedM
        ' 
        txtPrCosMedM.BackColor = Color.Snow
        txtPrCosMedM.BorderStyle = BorderStyle.FixedSingle
        txtPrCosMedM.Font = New Font("Gadugi", 8.25F)
        txtPrCosMedM.ForeColor = SystemColors.WindowText
        txtPrCosMedM.Location = New Point(141, 119)
        txtPrCosMedM.Name = "txtPrCosMedM"
        txtPrCosMedM.Size = New Size(60, 27)
        txtPrCosMedM.TabIndex = 87
        txtPrCosMedM.TextAlign = ContentAlignment.TopRight
        ' 
        ' txtPrCosMedR
        ' 
        txtPrCosMedR.BackColor = Color.Snow
        txtPrCosMedR.BorderStyle = BorderStyle.FixedSingle
        txtPrCosMedR.Font = New Font("Gadugi", 8.25F)
        txtPrCosMedR.ForeColor = SystemColors.WindowText
        txtPrCosMedR.Location = New Point(72, 119)
        txtPrCosMedR.Name = "txtPrCosMedR"
        txtPrCosMedR.Size = New Size(60, 27)
        txtPrCosMedR.TabIndex = 86
        txtPrCosMedR.TextAlign = ContentAlignment.TopRight
        ' 
        ' txtPrCosMedA
        ' 
        txtPrCosMedA.BackColor = Color.Snow
        txtPrCosMedA.BorderStyle = BorderStyle.FixedSingle
        txtPrCosMedA.Font = New Font("Gadugi", 8.25F)
        txtPrCosMedA.ForeColor = SystemColors.WindowText
        txtPrCosMedA.Location = New Point(212, 119)
        txtPrCosMedA.Name = "txtPrCosMedA"
        txtPrCosMedA.Size = New Size(60, 27)
        txtPrCosMedA.TabIndex = 85
        txtPrCosMedA.TextAlign = ContentAlignment.TopRight
        ' 
        ' txtPrCosTransM
        ' 
        txtPrCosTransM.BackColor = Color.Snow
        txtPrCosTransM.BorderStyle = BorderStyle.FixedSingle
        txtPrCosTransM.Font = New Font("Gadugi", 8.25F)
        txtPrCosTransM.ForeColor = SystemColors.WindowText
        txtPrCosTransM.Location = New Point(141, 86)
        txtPrCosTransM.Name = "txtPrCosTransM"
        txtPrCosTransM.Size = New Size(60, 27)
        txtPrCosTransM.TabIndex = 84
        txtPrCosTransM.TextAlign = ContentAlignment.TopRight
        ' 
        ' txtPrCosTransR
        ' 
        txtPrCosTransR.BackColor = Color.Snow
        txtPrCosTransR.BorderStyle = BorderStyle.FixedSingle
        txtPrCosTransR.Font = New Font("Gadugi", 8.25F)
        txtPrCosTransR.ForeColor = SystemColors.WindowText
        txtPrCosTransR.Location = New Point(72, 86)
        txtPrCosTransR.Name = "txtPrCosTransR"
        txtPrCosTransR.Size = New Size(60, 27)
        txtPrCosTransR.TabIndex = 83
        txtPrCosTransR.TextAlign = ContentAlignment.TopRight
        ' 
        ' txtPrCosTransA
        ' 
        txtPrCosTransA.BackColor = Color.Snow
        txtPrCosTransA.BorderStyle = BorderStyle.FixedSingle
        txtPrCosTransA.Font = New Font("Gadugi", 8.25F)
        txtPrCosTransA.ForeColor = SystemColors.WindowText
        txtPrCosTransA.Location = New Point(212, 86)
        txtPrCosTransA.Name = "txtPrCosTransA"
        txtPrCosTransA.Size = New Size(60, 27)
        txtPrCosTransA.TabIndex = 82
        txtPrCosTransA.TextAlign = ContentAlignment.TopRight
        ' 
        ' txtPrCosEntM
        ' 
        txtPrCosEntM.BackColor = Color.Snow
        txtPrCosEntM.BorderStyle = BorderStyle.FixedSingle
        txtPrCosEntM.Font = New Font("Gadugi", 8.25F)
        txtPrCosEntM.ForeColor = SystemColors.WindowText
        txtPrCosEntM.Location = New Point(141, 53)
        txtPrCosEntM.Name = "txtPrCosEntM"
        txtPrCosEntM.Size = New Size(60, 27)
        txtPrCosEntM.TabIndex = 81
        txtPrCosEntM.TextAlign = ContentAlignment.TopRight
        ' 
        ' txtPrCosEntR
        ' 
        txtPrCosEntR.BackColor = Color.Snow
        txtPrCosEntR.BorderStyle = BorderStyle.FixedSingle
        txtPrCosEntR.Font = New Font("Gadugi", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPrCosEntR.ForeColor = SystemColors.WindowText
        txtPrCosEntR.Location = New Point(72, 53)
        txtPrCosEntR.Name = "txtPrCosEntR"
        txtPrCosEntR.Size = New Size(60, 27)
        txtPrCosEntR.TabIndex = 80
        txtPrCosEntR.TextAlign = ContentAlignment.TopRight
        ' 
        ' txtPrCosEntA
        ' 
        txtPrCosEntA.BackColor = Color.Snow
        txtPrCosEntA.BorderStyle = BorderStyle.FixedSingle
        txtPrCosEntA.Font = New Font("Gadugi", 8.25F)
        txtPrCosEntA.ForeColor = SystemColors.WindowText
        txtPrCosEntA.Location = New Point(212, 53)
        txtPrCosEntA.Name = "txtPrCosEntA"
        txtPrCosEntA.Size = New Size(60, 27)
        txtPrCosEntA.TabIndex = 79
        txtPrCosEntA.TextAlign = ContentAlignment.TopRight
        ' 
        ' PedidosClientes
        ' 
        AutoScaleDimensions = New SizeF(7F, 16F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        BackColor = Color.AliceBlue
        ClientSize = New Size(1684, 918)
        Controls.Add(contenido)
        Font = New Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "PedidosClientes"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Pedidos de clientes"
        WindowState = FormWindowState.Maximized
        contenido.Panel1.ResumeLayout(False)
        contenido.Panel2.ResumeLayout(False)
        CType(contenido, ComponentModel.ISupportInitialize).EndInit()
        contenido.ResumeLayout(False)
        Cabecera.Panel1.ResumeLayout(False)
        Cabecera.Panel2.ResumeLayout(False)
        Cabecera.Panel2.PerformLayout()
        CType(Cabecera, ComponentModel.ISupportInitialize).EndInit()
        Cabecera.ResumeLayout(False)
        SplitContainer1.Panel1.ResumeLayout(False)
        SplitContainer1.Panel2.ResumeLayout(False)
        CType(SplitContainer1, ComponentModel.ISupportInitialize).EndInit()
        SplitContainer1.ResumeLayout(False)
        SplitContainer2.Panel1.ResumeLayout(False)
        SplitContainer2.Panel2.ResumeLayout(False)
        CType(SplitContainer2, ComponentModel.ISupportInitialize).EndInit()
        SplitContainer2.ResumeLayout(False)
        spGdPed.Panel1.ResumeLayout(False)
        spGdPed.Panel1.PerformLayout()
        spGdPed.Panel2.ResumeLayout(False)
        CType(spGdPed, ComponentModel.ISupportInitialize).EndInit()
        spGdPed.ResumeLayout(False)
        CType(dgPedido, ComponentModel.ISupportInitialize).EndInit()
        CType(dgPres, ComponentModel.ISupportInitialize).EndInit()
        SplitContainer4.Panel1.ResumeLayout(False)
        SplitContainer4.Panel2.ResumeLayout(False)
        CType(SplitContainer4, ComponentModel.ISupportInitialize).EndInit()
        SplitContainer4.ResumeLayout(False)
        CType(dgUltVenArt, ComponentModel.ISupportInitialize).EndInit()
        CType(dgUltVenCli, ComponentModel.ISupportInitialize).EndInit()
        SplitContainer5.Panel1.ResumeLayout(False)
        SplitContainer5.Panel2.ResumeLayout(False)
        CType(SplitContainer5, ComponentModel.ISupportInitialize).EndInit()
        SplitContainer5.ResumeLayout(False)
        SplitContainer6.Panel1.ResumeLayout(False)
        SplitContainer6.Panel2.ResumeLayout(False)
        CType(SplitContainer6, ComponentModel.ISupportInitialize).EndInit()
        SplitContainer6.ResumeLayout(False)
        CType(dgArtServ, ComponentModel.ISupportInitialize).EndInit()
        CType(dgConAcum, ComponentModel.ISupportInitialize).EndInit()
        gpbRiesgo.ResumeLayout(False)
        gpbRiesgo.PerformLayout()
        GroupBox7.ResumeLayout(False)
        GroupBox7.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents contenido As SplitContainer
    Private WithEvents Cabecera As SplitContainer
    Private WithEvents lblTit As Label
    Friend WithEvents lblobs As Label
    Friend WithEvents lblRep As Label
    Friend WithEvents txtNumPed As TextBox
    Friend WithEvents lblNum As Label
    Friend WithEvents lblAlm As Label
    Friend WithEvents lblFechaPed As Label
    Friend WithEvents cbAlm As ComboBox
    Friend WithEvents txtFechPed As MaskedTextBox
    Friend WithEvents sep1 As Label
    Friend WithEvents txtCli As TextBox
    Friend WithEvents txtDatCli As TextBox
    Friend WithEvents cbVend As ComboBox
    Friend WithEvents cbSubCli As ComboBox
    Friend WithEvents cbRuta As ComboBox
    Friend WithEvents lblRuta As Label
    Friend WithEvents txtObs As TextBox
    Friend WithEvents cbRep As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents cbTransp As ComboBox
    Friend WithEvents cbForEnv As ComboBox
    Friend WithEvents lblForEnv As Label
    Friend WithEvents lblTransp As Label
    Friend WithEvents lblGasTransp As Label
    Friend WithEvents lblNumPed As Label
    Friend WithEvents txtNPedCli As TextBox
    Friend WithEvents txtGasTransp As TextBox
    Friend WithEvents cbnotAvis As ComboBox
    Friend WithEvents lblNotAvis As Label
    Friend WithEvents txtD2 As TextBox
    Friend WithEvents txtD3 As TextBox
    Friend WithEvents lblDtos As Label
    Friend WithEvents txtD1 As TextBox
    Friend WithEvents lblDRep As Label
    Friend WithEvents chkMar As CheckBox
    Friend WithEvents chkMie As CheckBox
    Friend WithEvents chkJue As CheckBox
    Friend WithEvents chkVie As CheckBox
    Friend WithEvents chkSab As CheckBox
    Friend WithEvents chkLun As CheckBox
    Friend WithEvents chkPedCer As CheckBox
    Friend WithEvents lblVend As Label
    Friend WithEvents lblCli As Label
    Friend WithEvents lblSubCli As Label
    Friend WithEvents lblDatCli As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents SplitContainer2 As SplitContainer
    Friend WithEvents spGdPed As SplitContainer
    Friend WithEvents SplitContainer4 As SplitContainer
    Friend WithEvents SplitContainer5 As SplitContainer
    Friend WithEvents SplitContainer6 As SplitContainer
    Friend WithEvents GroupBox7 As GroupBox
    Friend WithEvents Label57 As Label
    Friend WithEvents Label56 As Label
    Friend WithEvents Label55 As Label
    Friend WithEvents Label54 As Label
    Friend WithEvents Button4 As Button
    Friend WithEvents txtPrVenMedM As Label
    Friend WithEvents txtPrVenMedR As Label
    Friend WithEvents txtPrVenMedA As Label
    Friend WithEvents Label49 As Label
    Friend WithEvents Label50 As Label
    Friend WithEvents Label51 As Label
    Friend WithEvents txtPrCosMedM As Label
    Friend WithEvents txtPrCosMedR As Label
    Friend WithEvents txtPrCosMedA As Label
    Friend WithEvents txtPrCosTransM As Label
    Friend WithEvents txtPrCosTransR As Label
    Friend WithEvents txtPrCosTransA As Label
    Friend WithEvents txtPrCosEntM As Label
    Friend WithEvents txtPrCosEntR As Label
    Friend WithEvents txtPrCosEntA As Label
    Friend WithEvents gpbRiesgo As GroupBox
    Friend WithEvents txtRiExce As TextBox
    Friend WithEvents txtRiConc As TextBox
    Friend WithEvents lblCobPdt As Label
    Friend WithEvents lblImpag As Label
    Friend WithEvents lblCobCart As Label
    Friend WithEvents lblRem As Label
    Friend WithEvents lblRiConc As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents lblTot As Label
    Friend WithEvents lblRiAlb As Label
    Friend WithEvents txtRiImpag As TextBox
    Friend WithEvents txtRiCobCart As TextBox
    Friend WithEvents txtRiTot As TextBox
    Friend WithEvents txtRiRem As TextBox
    Friend WithEvents txtRiCobPte As TextBox
    Friend WithEvents txtRiAlb As TextBox
    Friend WithEvents dgPedido As DataGridView
    Friend WithEvents dgPres As DataGridView
    Friend WithEvents dgUltVenArt As DataGridView
    Friend WithEvents dgUltVenCli As DataGridView
    Friend WithEvents dgArtServ As DataGridView
    Friend WithEvents dgConAcum As DataGridView
    Friend WithEvents numlin As DataGridViewTextBoxColumn
    Friend WithEvents numord As DataGridViewTextBoxColumn
    Friend WithEvents codart As DataGridViewTextBoxColumn
    Friend WithEvents descrip As DataGridViewTextBoxColumn
    Friend WithEvents cajas As DataGridViewTextBoxColumn
    Friend WithEvents unidades As DataGridViewTextBoxColumn
    Friend WithEvents kilos As DataGridViewTextBoxColumn
    Friend WithEvents precio As DataGridViewTextBoxColumn
    Friend WithEvents dtound As DataGridViewTextBoxColumn
    Friend WithEvents dtopor As DataGridViewTextBoxColumn
    Friend WithEvents prcneto As DataGridViewTextBoxColumn
    Friend WithEvents importe As DataGridViewTextBoxColumn
    Friend WithEvents tipiva As DataGridViewTextBoxColumn
    Friend WithEvents cerrado As DataGridViewTextBoxColumn
    Friend WithEvents tipprec As DataGridViewTextBoxColumn
    Friend WithEvents observac As DataGridViewTextBoxColumn
    Friend WithEvents undcaj As DataGridViewTextBoxColumn
    Friend WithEvents kilcaj As DataGridViewTextBoxColumn
    Friend WithEvents kilund As DataGridViewTextBoxColumn
    Friend WithEvents impesp As DataGridViewTextBoxColumn
    Friend WithEvents tipalm As DataGridViewTextBoxColumn
    Friend WithEvents campo_c As DataGridViewTextBoxColumn
    Friend WithEvents campo_u As DataGridViewTextBoxColumn
    Friend WithEvents campo_k As DataGridViewTextBoxColumn
    Friend WithEvents lote_tr As DataGridViewTextBoxColumn
    Friend WithEvents fchcad_tr As DataGridViewTextBoxColumn
    Friend WithEvents codtraz_tr As DataGridViewTextBoxColumn
    Friend WithEvents lblConAcum As Label
    Friend WithEvents lbl As Label
    Friend WithEvents lblUltVenArt As Label
    Friend WithEvents lblUltVen As Label
    Friend WithEvents lblArtServ As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents numlin1 As DataGridViewTextBoxColumn
    Friend WithEvents numlin2 As DataGridViewTextBoxColumn
    Friend WithEvents codartorig As DataGridViewTextBoxColumn
    Friend WithEvents nomartorig As DataGridViewTextBoxColumn
    Friend WithEvents presprod As DataGridViewTextBoxColumn
    Friend WithEvents nompresprod As DataGridViewTextBoxColumn
    Friend WithEvents sala As DataGridViewTextBoxColumn
    Friend WithEvents nomsala As DataGridViewTextBoxColumn
    Friend WithEvents observacPres As DataGridViewTextBoxColumn
    Friend WithEvents numlin2AS As DataGridViewTextBoxColumn
    Friend WithEvents fecha As DataGridViewTextBoxColumn
    Friend WithEvents cajasAS As DataGridViewTextBoxColumn
    Friend WithEvents unidadesAS As DataGridViewTextBoxColumn
    Friend WithEvents kilosAS As DataGridViewTextBoxColumn
    Friend WithEvents codfac As DataGridViewTextBoxColumn
    Friend WithEvents codalb As DataGridViewTextBoxColumn
    Friend WithEvents nlalb As DataGridViewTextBoxColumn
    Friend WithEvents fechaVA As DataGridViewTextBoxColumn
    Friend WithEvents dto1VA As DataGridViewTextBoxColumn
    Friend WithEvents dto2AV As DataGridViewTextBoxColumn
    Friend WithEvents dto3AV As DataGridViewTextBoxColumn
    Friend WithEvents cajasAV As DataGridViewTextBoxColumn
    Friend WithEvents unidadesAV As DataGridViewTextBoxColumn
    Friend WithEvents kilosAV As DataGridViewTextBoxColumn
    Friend WithEvents precioAV As DataGridViewTextBoxColumn
    Friend WithEvents dtoundAV As DataGridViewTextBoxColumn
    Friend WithEvents dtoporAV As DataGridViewTextBoxColumn
    Friend WithEvents importeAV As DataGridViewTextBoxColumn
    Friend WithEvents tipprecAV As DataGridViewTextBoxColumn
    Friend WithEvents prnetoAV As DataGridViewTextBoxColumn
    Friend WithEvents loteAV As DataGridViewTextBoxColumn
    Friend WithEvents fchcadAV As DataGridViewTextBoxColumn
    Friend WithEvents codfacAV As DataGridViewTextBoxColumn
    Friend WithEvents codalbAV As DataGridViewTextBoxColumn
    Friend WithEvents numordAV As DataGridViewTextBoxColumn
    Friend WithEvents fechaVC As DataGridViewTextBoxColumn
    Friend WithEvents dto1VC As DataGridViewTextBoxColumn
    Friend WithEvents dto2VC As DataGridViewTextBoxColumn
    Friend WithEvents dto3VC As DataGridViewTextBoxColumn
    Friend WithEvents codVC As DataGridViewTextBoxColumn
    Friend WithEvents descripVC As DataGridViewTextBoxColumn
    Friend WithEvents cajasVC As DataGridViewTextBoxColumn
    Friend WithEvents unidadesVC As DataGridViewTextBoxColumn
    Friend WithEvents kilosVC As DataGridViewTextBoxColumn
    Friend WithEvents precioVC As DataGridViewTextBoxColumn
    Friend WithEvents dtoundVC As DataGridViewTextBoxColumn
    Friend WithEvents dtoporVC As DataGridViewTextBoxColumn
    Friend WithEvents importeVC As DataGridViewTextBoxColumn
    Friend WithEvents tipprecVC As DataGridViewTextBoxColumn
    Friend WithEvents prnetoVC As DataGridViewTextBoxColumn
    Friend WithEvents loteVC As DataGridViewTextBoxColumn
    Friend WithEvents fchcadVC As DataGridViewTextBoxColumn
    Friend WithEvents codfacVC As DataGridViewTextBoxColumn
    Friend WithEvents codalbVC As DataGridViewTextBoxColumn
    Friend WithEvents numordVC As DataGridViewTextBoxColumn
    Friend WithEvents codartCon As DataGridViewTextBoxColumn
    Friend WithEvents descripCon As DataGridViewTextBoxColumn
    Friend WithEvents cajasCon As DataGridViewTextBoxColumn
    Friend WithEvents unidadesCon As DataGridViewTextBoxColumn
    Friend WithEvents kilosCon As DataGridViewTextBoxColumn
    Friend WithEvents tipprecCon As DataGridViewTextBoxColumn
    Friend WithEvents prmedioCon As DataGridViewTextBoxColumn
    Friend WithEvents importeCon As DataGridViewTextBoxColumn
End Class
