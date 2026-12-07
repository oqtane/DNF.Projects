using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using DNF.Projects.Migrations.EntityBuilders;
using DNF.Projects.Repository;

namespace DNF.Projects.Migrations
{
    [DbContext(typeof(ProjectContext))]
    [Migration("DNF.Projects.01.00.08.00")]
    public class SplitIssueAndPullRequestMetrics : MultiDatabaseMigration
    {
        public SplitIssueAndPullRequestMetrics(IDatabase database) : base(database)
        {
        }

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var projectActivityEntityBuilder = new ProjectActivityEntityBuilder(migrationBuilder, ActiveDatabase);
			projectActivityEntityBuilder.AddIntegerColumn("OpenIssues", true);
			projectActivityEntityBuilder.AddIntegerColumn("ClosedIssues", true);
            projectActivityEntityBuilder.AddIntegerColumn("OpenPullRequests", true);
            projectActivityEntityBuilder.AddIntegerColumn("ClosedPullRequests", true);
            // due to a bug in version < 1.0.8 the Issues value only contained Closed Issues - not Open + Closed
            projectActivityEntityBuilder.UpdateData("ClosedIssues", "Issues");
			projectActivityEntityBuilder.UpdateData("Issues", 0);
		}

		protected override void Down(MigrationBuilder migrationBuilder)
        {
            // not implemented
        }
    }
}
