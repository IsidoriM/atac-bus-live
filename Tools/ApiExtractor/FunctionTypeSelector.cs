using System;
using System.Windows.Forms;

public class FunctionTypeSelector : Form
{
    public bool ControllersSelected { get; private set; }
    public bool WebPagesSelected { get; private set; }

    private CheckBox chkControllers;
    private CheckBox chkWebPages;
    private Button btnOK;
    private Button btnCancel;
    private Label lblInstruction;

    public FunctionTypeSelector(string instructionText = "Seleziona le opzioni desiderate:")
    {
        this.Text = "";
        this.Width = 400;
        this.Height = 200;

        lblInstruction = new Label();
        lblInstruction.Text = instructionText;
        lblInstruction.Top = 20;
        lblInstruction.Left = 20;
        lblInstruction.Width = 350;

        chkControllers = new CheckBox();
        chkControllers.Text = "Controllers";
        chkControllers.Top = 50;
        chkControllers.Left = 20;

        chkWebPages = new CheckBox();
        chkWebPages.Text = "Web Pages";
        chkWebPages.Top = 80;
        chkWebPages.Left = 20;

        btnOK = new Button();
        btnOK.Text = "OK";
        btnOK.Top = 120;
        btnOK.Left = 40;
        btnOK.DialogResult = DialogResult.OK;
        btnOK.Click += new EventHandler(OK_Click);

        btnCancel = new Button();
        btnCancel.Text = "Annulla";
        btnCancel.Top = 120;
        btnCancel.Left = 120;
        btnCancel.DialogResult = DialogResult.Cancel;

        this.Controls.Add(lblInstruction);
        this.Controls.Add(chkControllers);
        this.Controls.Add(chkWebPages);
        this.Controls.Add(btnOK);
        this.Controls.Add(btnCancel);

        this.AcceptButton = btnOK;
        this.CancelButton = btnCancel;
    }

    private void OK_Click(object sender, EventArgs e)
    {
        ControllersSelected = chkControllers.Checked;
        WebPagesSelected = chkWebPages.Checked;
        this.Close();
    }

    public static (bool controllers, bool webPages)? Show(string instructionText)
    {
        using (var form = new FunctionTypeSelector(instructionText))
        {
            var result = form.ShowDialog();
            if (result == DialogResult.OK)
            {
                return (form.ControllersSelected, form.WebPagesSelected);
            }
            else
            {
                return null;
            }
        }
    }
}
