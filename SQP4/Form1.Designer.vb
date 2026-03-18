<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        txtNum1 = New TextBox()
        txtNum3 = New TextBox()
        txtNum2 = New TextBox()
        btnSum = New Button()
        btnQuotient = New Button()
        btnProduct = New Button()
        btnClear = New Button()
        lblResult = New Label()
        SuspendLayout()
        ' 
        ' txtNum1
        ' 
        txtNum1.Location = New Point(152, -6)
        txtNum1.Name = "txtNum1"
        txtNum1.Size = New Size(150, 31)
        txtNum1.TabIndex = 0
        ' 
        ' txtNum3
        ' 
        txtNum3.Location = New Point(152, 77)
        txtNum3.Name = "txtNum3"
        txtNum3.Size = New Size(150, 31)
        txtNum3.TabIndex = 2
        ' 
        ' txtNum2
        ' 
        txtNum2.Location = New Point(152, 31)
        txtNum2.Name = "txtNum2"
        txtNum2.Size = New Size(150, 31)
        txtNum2.TabIndex = 3
        ' 
        ' btnSum
        ' 
        btnSum.Location = New Point(180, 153)
        btnSum.Name = "btnSum"
        btnSum.Size = New Size(112, 34)
        btnSum.TabIndex = 4
        btnSum.Text = "Sum"
        btnSum.UseVisualStyleBackColor = True
        ' 
        ' btnQuotient
        ' 
        btnQuotient.Location = New Point(180, 193)
        btnQuotient.Name = "btnQuotient"
        btnQuotient.Size = New Size(112, 34)
        btnQuotient.TabIndex = 5
        btnQuotient.Text = "Quotient"
        btnQuotient.UseVisualStyleBackColor = True
        ' 
        ' btnProduct
        ' 
        btnProduct.Location = New Point(180, 231)
        btnProduct.Name = "btnProduct"
        btnProduct.Size = New Size(112, 34)
        btnProduct.TabIndex = 6
        btnProduct.Text = "Product"
        btnProduct.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(336, 231)
        btnClear.Name = "btnClear"
        btnClear.RightToLeft = RightToLeft.Yes
        btnClear.Size = New Size(112, 34)
        btnClear.TabIndex = 7
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' lblResult
        ' 
        lblResult.AutoSize = True
        lblResult.Location = New Point(345, 153)
        lblResult.Name = "lblResult"
        lblResult.Size = New Size(63, 25)
        lblResult.TabIndex = 8
        lblResult.Text = "Label1"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lblResult)
        Controls.Add(btnClear)
        Controls.Add(btnProduct)
        Controls.Add(btnQuotient)
        Controls.Add(btnSum)
        Controls.Add(txtNum2)
        Controls.Add(txtNum3)
        Controls.Add(txtNum1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtNum1 As TextBox
    Friend WithEvents txtNum3 As TextBox
    Friend WithEvents txtNum2 As TextBox
    Friend WithEvents btnSum As Button
    Friend WithEvents btnQuotient As Button
    Friend WithEvents btnProduct As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents lblResult As Label

End Class
