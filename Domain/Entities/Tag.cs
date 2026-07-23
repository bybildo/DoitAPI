using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Tag
    {
        public long Id { get; private set; }
        public string Text { get; private set; }

        public ICollection<LessonTag> LessonTags { get; set; } = [];

        private Tag() { }
        public Tag(string text)
        {
            Text = text;
        }
    }
}
