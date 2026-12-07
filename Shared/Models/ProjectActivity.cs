using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace DNF.Projects.Models
{
    [Table("DNFProjectActivity")]
    public class ProjectActivity 
    {
        public int ProjectActivityId { get; set; }
        public int ProjectId { get; set; }
        public DateTime Date { get; set; }
        public int Watchers { get; set; }
        public int Stars { get; set; }
        public int Forks { get; set; }
        public int Contributors { get; set; }
        public int Commits { get; set; }
		// Issues cannot be a calculated value because historically this module only tracked the total number of Issues and not the number of Open or Closed Issues
		public int Issues { get; set; }
		public int? OpenIssues { get; set; }
		public int? ClosedIssues { get; set; }
		// PullRequests cannot be a calculated value because historically this module only tracked the total number of Pull Requests and not the number of Open or Closed Pull Requests
		public int PullRequests { get; set; }
        public int? OpenPullRequests { get; set; }
        public int? ClosedPullRequests { get; set; }

        public int Downloads { get; set; }

        public Project Project { get; set; }
    }
}
