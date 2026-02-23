namespace PrintedEditionLibrary;

public class Bulletin : PrintedEdition
{
    public Bulletin(
        string isbn,
        string publisherAddress,
        string chiefEditorFullName,
        string chiefEditorAddress,
        string periodicity,
        int circulation,
        string website)
        : base(
            "Бюлетень",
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
