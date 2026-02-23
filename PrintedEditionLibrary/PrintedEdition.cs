namespace PrintedEditionLibrary;

public class PrintedEdition
{
    public string Type { get; set; }
    public string ISBN { get; set; }
    public string PublisherAddress { get; set; }
    public string ChiefEditorFullName { get; set; }
    public string ChiefEditorAddress { get; set; }
    public string Periodicity { get; set; }
    public int Circulation { get; set; }
    public string Website { get; set; }

    public PrintedEdition(
        string type,
        string isbn,
        string publisherAddress,
        string chiefEditorFullName,
        string chiefEditorAddress,
        string periodicity,
        int circulation,
        string website)
    {
        Type = type;
        ISBN = isbn;
        PublisherAddress = publisherAddress;
        ChiefEditorFullName = chiefEditorFullName;
        ChiefEditorAddress = chiefEditorAddress;
        Periodicity = periodicity;
        Circulation = circulation;
        Website = website;
    }
}
