using System;
using System.Collections.Generic;

#nullable disable

namespace Triumph.Models
{
    public partial class Scholarship
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string SchoolCollegeUniversity { get; set; }
        public string Email { get; set; }
        public string ParentGuardian { get; set; }
        public string ProgrammeDiscipline { get; set; }
        public string Phone { get; set; }
        public string Subject { get; set; }
        public string EntranceDate { get; set; }
        public string ExpectedGraduationDate { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Message { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
