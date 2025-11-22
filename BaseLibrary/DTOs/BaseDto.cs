namespace BaseLibrary.DTOs
{
    /// <summary>
    /// Base DTO for entities with common properties
    /// </summary>
    public abstract class BaseDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}
