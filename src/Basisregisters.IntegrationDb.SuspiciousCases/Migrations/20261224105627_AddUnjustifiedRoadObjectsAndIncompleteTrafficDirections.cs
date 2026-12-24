using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Basisregisters.IntegrationDb.SuspiciousCases.Migrations
{
    using Views;

    /// <inheritdoc />
    public partial class AddUnjustifiedRoadObjectsAndIncompleteTrafficDirections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(SuspiciousCaseCountConfiguration.Drop);

            migrationBuilder.Sql(UnjustifiedValidationRoadNodeConfiguration.Create);
            migrationBuilder.Sql(UnjustifiedGradeJunctionConfiguration.Create);
            migrationBuilder.Sql(RoadSegmentWithIncompleteTrafficDirectionsConfiguration.Create);

            migrationBuilder.Sql(SuspiciousCaseCountConfiguration.Create);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
