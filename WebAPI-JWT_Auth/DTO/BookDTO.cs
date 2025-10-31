namespace WebAPI_JWT_Auth.DTO
{
    public class BookDTO
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public string Img { get; set; }
        public DateTime PublishDate { get; set; }

        // Include only what need
        public string AuthorName { get; set; }
        public int AuthorId { get; set; }
        
    }
}
