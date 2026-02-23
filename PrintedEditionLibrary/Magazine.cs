namespace PrintedEditionLibrary;

public class Magazine : PrintedEdition
{
    public Magazine(
        string isbn,
        string publisherAddress,
        string chiefEditorFullName,
        string chiefEditorAddress,
        string periodicity,
        int circulation,
        string website)
        : base(
            "Журнал",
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
