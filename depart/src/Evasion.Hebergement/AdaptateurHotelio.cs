namespace Evasion.Hebergement;

public class AdaptateurHotelio : IFournisseurHebergement
{
    private readonly HotelioClient _client;

    public AdaptateurHotelio(HotelioClient client) => _client = client;

}