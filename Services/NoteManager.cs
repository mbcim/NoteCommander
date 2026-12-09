using Exceptions;
using Models.Interfaces;
using System.ComponentModel;

namespace Services;

public class NoteManager
{
    private BindingList<INote> _notesList = new BindingList<INote>();

    public BindingList<INote> NotesList
    {
        get => _notesList;
    }

    public void AddNote(INote note)
    {
        var titleExists = _notesList.Any(theNote => theNote.Title == note.Title);
        if(titleExists)
        {
            throw new TitleExistsException();
        }
        
        _notesList.Add(note);
    }

    public void Delete(INote note)
    {
        _notesList.Remove(note);
    }
}