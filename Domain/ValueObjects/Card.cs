namespace Domain.ValueObjects
{
    public class Card
    {
        public Guid TermId { get; set; }
        public Guid DefinitionId { get; set; }

        public Card(Guid termId, Guid definitionId)
        {
            TermId = termId;
            DefinitionId = definitionId;
        }
    }
}
