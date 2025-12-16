using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Npgsql;
using StudentManagementSystem.DataModels;
using StudentManagementSystem.Web.Data;


namespace StudentManagementSystem.Web.Service
{
    public class StudentService
    {
        private IDbContextFactory<StudentExamPracticeContext> _contextFactory { get; set; }

        public StudentService(IDbContextFactory<StudentExamPracticeContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Student>> GetAllStudent()
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {

                    var b = await context.Students
                        .OrderBy(c => c.Studentid)
                        .ToListAsync();
                    return b;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<DataModels.Student?> GetStudentId(int? id)
        {
            if (id == null)
            {
                return null;
            }

            using (var context = _contextFactory.CreateDbContext())
            {
                return await context.Students
                    .Where(c => c.Studentid == id)
                    .FirstOrDefaultAsync();
            }
        }
        public async Task<Student> AddStudent(Student student)
        {
            using var db = _contextFactory.CreateDbContext();
            using var trans = await db.Database.BeginTransactionAsync();

            try
            {
                db.Students.Add(student);
                await db.SaveChangesAsync();

                await trans.CommitAsync();
                return student;
            }
            catch
            {
                await trans.RollbackAsync();
                throw;
            }
        }
        public async Task UpdateStudent(Student Student)
        {
            // ตัวอย่างการใช้ Entity Framework Core เพื่ออัปเดตข้อมูล Campus ในฐานข้อมูล
            using (var context = _contextFactory.CreateDbContext())
            {
                var update = await context.Students.FindAsync(Student.Studentid);
                if (update != null)
                {
                    update.Name = Student.Name;
                    update.Major = Student.Major;
                    update.Gpa = Student.Gpa;
                    // สามารถอัปเดต properties อื่นๆ ตามต้องการได้

                    // บันทึกการเปลี่ยนแปลงลงในฐานข้อมูล
                    await context.SaveChangesAsync();
                }
                else
                {
                    // ไม่พบ Campus ที่ต้องการอัปเดต
                    // สามารถเลือกที่จะโยน Exception หรือทำการจัดการตามต้องการ
                    throw new Exception("ไม่พบ Campus ที่ต้องการอัปเดต");
                }
            }
        }

        public async Task DeleteStudent(int id)
        {
            using (var context = _contextFactory.CreateDbContext())
            {
                var data = await GetStudentId(id);

                if (data != null)
                {
                    context.Remove(data);
                    await context.SaveChangesAsync();
                }
            }
        }


    }
}
