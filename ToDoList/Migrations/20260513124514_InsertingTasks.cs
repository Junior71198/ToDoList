using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ToDoList.Migrations
{
    /// <inheritdoc />
    public partial class InsertingTasks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("insert into Tasks (title, description, deadLine, filename) values ('maecenas', 'Donec diam neque, vestibulum eget, vulputate ut, ultrices vel, augue.', '11/1/2025', 'amet');insert into Tasks (title, description, deadLine, filename) values ('elit proin', 'In hac habitasse platea dictumst.', '7/19/2025', 'metus');insert into Tasks (title, description, deadLine, filename) values ('etiam', 'Suspendisse ornare consequat lectus.', '1/5/2025', 'et');insert into Tasks (title, description, deadLine, filename) values ('lacinia', 'Duis aliquam convallis nunc.', '7/1/2026', 'curae');insert into Tasks (title, description, deadLine, filename) values ('faucibus', 'In hac habitasse platea dictumst.', '6/27/2026', 'curabitur convallis');insert into Tasks (title, description, deadLine, filename) values ('massa id', 'Vivamus tortor.', '4/2/2026', 'donec vitae');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Delete from Tasks");
        }
    }
}
