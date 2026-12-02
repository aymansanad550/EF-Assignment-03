using Microsoft.EntityFrameworkCore;
using OnlineLearning.Entities;

namespace OnlineLearning;

public static class SeedData
{
    public static void Seed(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Instructor>().HasData(
            new Instructor { Id = 1, FullName = "Mona Hassan", Email = "mona.hassan@learn.com", Bio = "Backend developer and trainer", JoinedDate = new DateTime(2022, 1, 10) },
            new Instructor { Id = 2, FullName = "Karim Adel", Email = "karim.adel@learn.com", JoinedDate = new DateTime(2023, 3, 5) });

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Programming", Description = "Software development courses" },
            new Category { Id = 2, Name = "Backend", ParentCategoryId = 1 },
            new Category { Id = 3, Name = "ASP.NET", ParentCategoryId = 2 },
            new Category { Id = 4, Name = "Frontend", ParentCategoryId = 1 },
            new Category { Id = 5, Name = "Design", Description = "Design and creativity" });

        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Title = "ASP.NET Core MVC", Description = "Build web apps with MVC", Price = 1200m, Level = CourseLevel.Intermediate, IsPublished = true, PublishedDate = new DateTime(2024, 1, 15), InstructorId = 1, CategoryId = 3 },
            new Course { Id = 2, Title = "C# Fundamentals", Price = 600m, Level = CourseLevel.Beginner, IsPublished = true, PublishedDate = new DateTime(2024, 2, 1), InstructorId = 1, CategoryId = 2 },
            new Course { Id = 3, Title = "Advanced EF Core", Description = "Deep dive into EF Core", Price = 1500m, Level = CourseLevel.Advanced, IsPublished = false, InstructorId = 2, CategoryId = 2 },
            new Course { Id = 4, Title = "UI Design Basics", Price = 450m, Level = CourseLevel.Beginner, IsPublished = true, PublishedDate = new DateTime(2024, 3, 10), InstructorId = 2, CategoryId = 5 });

        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, FullName = "Ahmed Samir", Email = "ahmed.samir@mail.com", DateOfBirth = new DateTime(2000, 5, 20) },
            new Student { Id = 2, FullName = "Sara Ali", Email = "sara.ali@mail.com", DateOfBirth = new DateTime(2001, 8, 14) },
            new Student { Id = 3, FullName = "Omar Khaled", Email = "omar.khaled@mail.com", DateOfBirth = new DateTime(1999, 12, 2) });

        modelBuilder.Entity<Enrollment>().HasData(
            new Enrollment { StudentId = 1, CourseId = 1, EnrollmentDate = new DateTime(2024, 4, 1), Progress = 100, Status = EnrollmentStatus.Completed, FinalGrade = 92.5m },
            new Enrollment { StudentId = 2, CourseId = 1, EnrollmentDate = new DateTime(2024, 4, 3), Progress = 40, Status = EnrollmentStatus.Active },
            new Enrollment { StudentId = 1, CourseId = 2, EnrollmentDate = new DateTime(2024, 4, 5), Progress = 10, Status = EnrollmentStatus.Dropped });
    }
}
