namespace PeliculasAPI.DTOs
{
    public class LandingPageDTO
    {
        public List<PeliculaDTo> EnCines { get; set; } = new List<PeliculaDTo>();
        public List<PeliculaDTo> ProximosEstrenos { get; set; } = new List<PeliculaDTo>();
    }
}
