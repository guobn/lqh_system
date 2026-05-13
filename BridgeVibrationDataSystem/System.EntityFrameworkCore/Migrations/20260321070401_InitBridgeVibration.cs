using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace System.EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class InitBridgeVibration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnalysisType",
                columns: table => new
                {
                    AnalysisTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IntervalDays = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalysisType", x => x.AnalysisTypeId);
                });

            migrationBuilder.CreateTable(
                name: "Bridge",
                columns: table => new
                {
                    BridgeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BridgeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    BridgeType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ConstructionYear = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Length = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    Width = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    NaturalFrequency = table.Column<decimal>(type: "DECIMAL(10,3)", nullable: false),
                    DampingRatio = table.Column<decimal>(type: "DECIMAL(10,4)", nullable: false),
                    ThermalExpansion = table.Column<decimal>(type: "DECIMAL(20,10)", nullable: false),
                    RoughnessCoeff = table.Column<decimal>(type: "DECIMAL(10,4)", nullable: false),
                    MaxDisplacement = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    MaxStrain = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    FrequencyLowerBound = table.Column<decimal>(type: "DECIMAL(10,3)", nullable: false),
                    FrequencyUpperBound = table.Column<decimal>(type: "DECIMAL(10,3)", nullable: false),
                    MaxAcceleration = table.Column<decimal>(type: "DECIMAL(10,3)", nullable: false),
                    MinTemperature = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    MaxTemperature = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    MinHumidity = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    MaxHumidity = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    MaxWindSpeed = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    MaxVehicleCount = table.Column<int>(type: "int", nullable: false),
                    MaxAvgSpeed = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: false),
                    MaxTrafficIntensity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bridge", x => x.BridgeId);
                });

            migrationBuilder.CreateTable(
                name: "Permission",
                columns: table => new
                {
                    PermissionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PermissionName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permission", x => x.PermissionId);
                });

            migrationBuilder.CreateTable(
                name: "Role",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Role", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "SensorType",
                columns: table => new
                {
                    SensorTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SensorType", x => x.SensorTypeId);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "RolePermission",
                columns: table => new
                {
                    RolePermissionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermission", x => x.RolePermissionId);
                    table.ForeignKey(
                        name: "FK_RolePermission_Permission_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permission",
                        principalColumn: "PermissionId");
                    table.ForeignKey(
                        name: "FK_RolePermission_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "RoleId");
                });

            migrationBuilder.CreateTable(
                name: "Sensor",
                columns: table => new
                {
                    SensorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SensorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SensorTypeId = table.Column<int>(type: "int", nullable: false),
                    BridgeId = table.Column<int>(type: "int", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    InstallationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Active"),
                    MinRange = table.Column<decimal>(type: "DECIMAL(18,6)", nullable: true),
                    MaxRange = table.Column<decimal>(type: "DECIMAL(18,6)", nullable: true),
                    SampleRate = table.Column<int>(type: "int", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sensor", x => x.SensorId);
                    table.ForeignKey(
                        name: "FK_Sensor_Bridge_BridgeId",
                        column: x => x.BridgeId,
                        principalTable: "Bridge",
                        principalColumn: "BridgeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Sensor_SensorType_SensorTypeId",
                        column: x => x.SensorTypeId,
                        principalTable: "SensorType",
                        principalColumn: "SensorTypeId");
                });

            migrationBuilder.CreateTable(
                name: "BridgeAnalysisData",
                columns: table => new
                {
                    AnalysisId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BridgeId = table.Column<int>(type: "int", nullable: false),
                    AnalysisTypeId = table.Column<int>(type: "int", nullable: false),
                    AnalysisTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HealthIndex = table.Column<decimal>(type: "DECIMAL(5,2)", nullable: true),
                    FrequencyScore = table.Column<decimal>(type: "DECIMAL(5,2)", nullable: true),
                    StrainScore = table.Column<decimal>(type: "DECIMAL(5,2)", nullable: true),
                    DisplacementScore = table.Column<decimal>(type: "DECIMAL(5,2)", nullable: true),
                    AccelerationScore = table.Column<decimal>(type: "DECIMAL(5,2)", nullable: true),
                    WindScore = table.Column<decimal>(type: "DECIMAL(5,2)", nullable: true),
                    TrafficScore = table.Column<decimal>(type: "DECIMAL(5,2)", nullable: true),
                    DetailsJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BridgeAnalysisData", x => x.AnalysisId);
                    table.ForeignKey(
                        name: "FK_BridgeAnalysisData_AnalysisType_AnalysisTypeId",
                        column: x => x.AnalysisTypeId,
                        principalTable: "AnalysisType",
                        principalColumn: "AnalysisTypeId");
                    table.ForeignKey(
                        name: "FK_BridgeAnalysisData_Bridge_BridgeId",
                        column: x => x.BridgeId,
                        principalTable: "Bridge",
                        principalColumn: "BridgeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BridgeAnalysisData_User_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "User",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceTask",
                columns: table => new
                {
                    TaskId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BridgeId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Priority = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AssignedTo = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletionNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceTask", x => x.TaskId);
                    table.ForeignKey(
                        name: "FK_MaintenanceTask_Bridge_BridgeId",
                        column: x => x.BridgeId,
                        principalTable: "Bridge",
                        principalColumn: "BridgeId");
                    table.ForeignKey(
                        name: "FK_MaintenanceTask_User_AssignedTo",
                        column: x => x.AssignedTo,
                        principalTable: "User",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_MaintenanceTask_User_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "User",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "SystemLog",
                columns: table => new
                {
                    LogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LogTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Details = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IPAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemLog", x => x.LogId);
                    table.ForeignKey(
                        name: "FK_SystemLog_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "UserRole",
                columns: table => new
                {
                    UserRoleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRole", x => x.UserRoleId);
                    table.ForeignKey(
                        name: "FK_UserRole_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "RoleId");
                    table.ForeignKey(
                        name: "FK_UserRole_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "AlarmRecord",
                columns: table => new
                {
                    AlarmId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BridgeId = table.Column<int>(type: "int", nullable: false),
                    SensorId = table.Column<int>(type: "int", nullable: true),
                    AlarmTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    AlarmLevel = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AlarmType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Value = table.Column<decimal>(type: "DECIMAL(18,6)", nullable: true),
                    Threshold = table.Column<decimal>(type: "DECIMAL(18,6)", nullable: true),
                    IsAcknowledged = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    AcknowledgedBy = table.Column<int>(type: "int", nullable: true),
                    AcknowledgedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Resolved = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Resolution = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlarmRecord", x => x.AlarmId);
                    table.ForeignKey(
                        name: "FK_AlarmRecord_Bridge_BridgeId",
                        column: x => x.BridgeId,
                        principalTable: "Bridge",
                        principalColumn: "BridgeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AlarmRecord_Sensor_SensorId",
                        column: x => x.SensorId,
                        principalTable: "Sensor",
                        principalColumn: "SensorId");
                    table.ForeignKey(
                        name: "FK_AlarmRecord_User_AcknowledgedBy",
                        column: x => x.AcknowledgedBy,
                        principalTable: "User",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "SensorData",
                columns: table => new
                {
                    DataId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SensorId = table.Column<int>(type: "int", nullable: false),
                    RecordTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValueFloat1 = table.Column<decimal>(type: "DECIMAL(18,6)", nullable: true),
                    ValueFloat2 = table.Column<decimal>(type: "DECIMAL(18,6)", nullable: true),
                    ValueFloat3 = table.Column<decimal>(type: "DECIMAL(18,6)", nullable: true),
                    ValueFloat4 = table.Column<decimal>(type: "DECIMAL(18,6)", nullable: true),
                    ValueFloat5 = table.Column<decimal>(type: "DECIMAL(18,6)", nullable: true),
                    ValueFloat6 = table.Column<decimal>(type: "DECIMAL(18,6)", nullable: true),
                    ValueInt1 = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SensorData", x => x.DataId);
                    table.ForeignKey(
                        name: "FK_SensorData_Sensor_SensorId",
                        column: x => x.SensorId,
                        principalTable: "Sensor",
                        principalColumn: "SensorId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceRecord",
                columns: table => new
                {
                    RecordId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BridgeId = table.Column<int>(type: "int", nullable: false),
                    TaskId = table.Column<int>(type: "int", nullable: true),
                    MaintenanceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaintenanceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    PerformedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Cost = table.Column<decimal>(type: "DECIMAL(10,2)", nullable: true),
                    Attachments = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceRecord", x => x.RecordId);
                    table.ForeignKey(
                        name: "FK_MaintenanceRecord_Bridge_BridgeId",
                        column: x => x.BridgeId,
                        principalTable: "Bridge",
                        principalColumn: "BridgeId");
                    table.ForeignKey(
                        name: "FK_MaintenanceRecord_MaintenanceTask_TaskId",
                        column: x => x.TaskId,
                        principalTable: "MaintenanceTask",
                        principalColumn: "TaskId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AlarmRecord_AcknowledgedBy",
                table: "AlarmRecord",
                column: "AcknowledgedBy");

            migrationBuilder.CreateIndex(
                name: "IX_AlarmRecord_BridgeId",
                table: "AlarmRecord",
                column: "BridgeId");

            migrationBuilder.CreateIndex(
                name: "IX_AlarmRecord_SensorId",
                table: "AlarmRecord",
                column: "SensorId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalysisType_TypeName",
                table: "AnalysisType",
                column: "TypeName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BridgeAnalysisData_AnalysisTypeId",
                table: "BridgeAnalysisData",
                column: "AnalysisTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_BridgeAnalysisData_BridgeId",
                table: "BridgeAnalysisData",
                column: "BridgeId");

            migrationBuilder.CreateIndex(
                name: "IX_BridgeAnalysisData_CreatedBy",
                table: "BridgeAnalysisData",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRecord_BridgeId",
                table: "MaintenanceRecord",
                column: "BridgeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRecord_TaskId",
                table: "MaintenanceRecord",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceTask_AssignedTo",
                table: "MaintenanceTask",
                column: "AssignedTo");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceTask_BridgeId",
                table: "MaintenanceTask",
                column: "BridgeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceTask_CreatedBy",
                table: "MaintenanceTask",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Permission_PermissionName",
                table: "Permission",
                column: "PermissionName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Role_RoleName",
                table: "Role",
                column: "RoleName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RolePermission_PermissionId",
                table: "RolePermission",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "UQ_RolePermission",
                table: "RolePermission",
                columns: new[] { "RoleId", "PermissionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sensor_BridgeId",
                table: "Sensor",
                column: "BridgeId");

            migrationBuilder.CreateIndex(
                name: "IX_Sensor_SensorCode",
                table: "Sensor",
                column: "SensorCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sensor_SensorTypeId",
                table: "Sensor",
                column: "SensorTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SensorData_RecordTime",
                table: "SensorData",
                column: "RecordTime");

            migrationBuilder.CreateIndex(
                name: "IX_SensorData_SensorId",
                table: "SensorData",
                column: "SensorId");

            migrationBuilder.CreateIndex(
                name: "IX_SensorType_TypeName",
                table: "SensorType",
                column: "TypeName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemLog_UserId",
                table: "SystemLog",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_User_Username",
                table: "User",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRole_RoleId",
                table: "UserRole",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "UQ_UserRole",
                table: "UserRole",
                columns: new[] { "UserId", "RoleId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlarmRecord");

            migrationBuilder.DropTable(
                name: "BridgeAnalysisData");

            migrationBuilder.DropTable(
                name: "MaintenanceRecord");

            migrationBuilder.DropTable(
                name: "RolePermission");

            migrationBuilder.DropTable(
                name: "SensorData");

            migrationBuilder.DropTable(
                name: "SystemLog");

            migrationBuilder.DropTable(
                name: "UserRole");

            migrationBuilder.DropTable(
                name: "AnalysisType");

            migrationBuilder.DropTable(
                name: "MaintenanceTask");

            migrationBuilder.DropTable(
                name: "Permission");

            migrationBuilder.DropTable(
                name: "Sensor");

            migrationBuilder.DropTable(
                name: "Role");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "Bridge");

            migrationBuilder.DropTable(
                name: "SensorType");
        }
    }
}
