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
            migrationBuilder.RenameColumn(
                name: RewriteName("Issues"),
                table: RewriteName("DNFProjectActivity"),
                newName: RewriteName("ClosedIssues"));
            var projectActivityEntityBuilder = new ProjectActivityEntityBuilder(migrationBuilder, ActiveDatabase);
            projectActivityEntityBuilder.AddIntegerColumn("OpenIssues", true);
            projectActivityEntityBuilder.AddIntegerColumn("OpenPullRequests", true);
            projectActivityEntityBuilder.AddIntegerColumn("ClosedPullRequests", true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: RewriteName("ClosedPullRequests"),
                table: RewriteName("DNFProjectActivity"));
            migrationBuilder.DropColumn(
                name: RewriteName("OpenPullRequests"),
                table: RewriteName("DNFProjectActivity"));
            migrationBuilder.DropColumn(
                name: RewriteName("OpenIssues"),
                table: RewriteName("DNFProjectActivity"));
            migrationBuilder.RenameColumn(
                name: RewriteName("ClosedIssues"),
                table: RewriteName("DNFProjectActivity"),
                newName: RewriteName("Issues"));
        }
    }
}
