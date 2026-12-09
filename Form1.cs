using Services;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Models;
using Models.Interfaces;

public partial class Form1 : Form
{
    private NoteManager _noteManager;

    public Form1(NoteManager noteManager)
    {
        _noteManager = noteManager;
        InitializeComponent();
        enableTodoControls(false);
        checkBoxTodos.Checked = false;

        BindingSource noteManagerBindingSource = new BindingSource();
        noteManagerBindingSource.DataSource = _noteManager.NotesList;

        listBoxNotes.DataSource = noteManagerBindingSource;

        textBoxTitle.DataBindings.Add("Text", noteManagerBindingSource, "Title");
        richTextBoxNote.DataBindings.Add("Text", noteManagerBindingSource, "Content");

    }

    private void checkBoxTodos_CheckedChanged(object sender, EventArgs e)
    {
        enableTodoControls(checkBoxTodos.Checked);
    }

    private void enableTodoControls(bool enable)
    {
        textBoxTodoTitle.Enabled = enable;
        checkedListBoxTodos.Enabled = enable;
        buttonAddTodo.Enabled = enable;
        buttonDeleteTodo.Enabled = enable;
    }

    private void buttonAddNote_Click(object sender, EventArgs e)
    {
        var title = Interaction.InputBox("Geben Sie den Titel der Notiz ein:", "Neue Notiz", "Titel");
        if(title.Length < 5)
        {
            MessageBox.Show("Der Titel muss mindestens 5 Zeichen lang sein.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (!string.IsNullOrEmpty(title))
        {
            _noteManager.AddNote(new Note { Title = title, Content = "" });            
            checkBoxTodos.Checked = false;
            enableTodoControls(false);
        }
    }

    private void buttonDeleteNote_Click(object sender, EventArgs e)
    {
        if (listBoxNotes.SelectedItem == null)
        {
            MessageBox.Show("Bitte wählen Sie eine Notiz zum Löschen aus.", "Keine Notiz ausgewählt", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        INote selectedNote = (INote)listBoxNotes.SelectedItem;
        DialogResult answer = MessageBox.Show(
            "Möchten Sie die Notiz \"" + selectedNote.Title + "\" löschen?",
            "Notiz löschen",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (answer == DialogResult.Yes)
        {
            _noteManager.Delete(selectedNote);
        }
    }
}