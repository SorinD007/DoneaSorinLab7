namespace DoneaSorinLab7;

public class ValidationBehaviour : Behavior<Editor>
{
    protected override void OnAttachedTo(Editor entry)
    {
        entry.TextChanged += OnEntryTextChanged;
        base.OnAttachedTo(entry);
    }

    protected override void OnDetachingFrom(Editor entry)
    {
        entry.TextChanged -= OnEntryTextChanged;
        base.OnDetachingFrom(entry);
    }


    void OnEntryTextChanged(object? sender, TextChangedEventArgs args)
    {

        var editor = sender as Editor;
        if (editor != null)
        {
            editor.BackgroundColor = string.IsNullOrEmpty(args.NewTextValue)
                ? Color.FromRgba("#AA4A44")
                : Color.FromRgba("#FFFFFF");
        }
    }
}