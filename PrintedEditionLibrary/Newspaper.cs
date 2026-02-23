namespace PrintedEditionLibrary;

public class Newspaper : PrintedEdition
{
    public Newspaper(
        string isbn,
        string publisherAddress,
        string chiefEditorFullName,
        string chiefEditorAddress,
        string periodicity,
        int circulation,
        string website)
        : base(
            "Газета",
            isbn,
            publisherAddress,
            chiefEditorFullName,
            chiefEditorAddress,
            periodicity,
            circulation,
            website)
    {
    }
}
