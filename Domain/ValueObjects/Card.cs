namespace Domain.ValueObjects
{
    public class Card
    {
        Guid TermId { get; set; }
        Guid DefinitionId { get; set; }

        public Card(Guid termId, Guid definitionId)
        {
            TermId = termId;
            DefinitionId = definitionId;
        }
    }
}
