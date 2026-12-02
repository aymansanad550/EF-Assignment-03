using Microsoft.EntityFrameworkCore;
using OnlineLearning.Entities;

namespace OnlineLearning;

public class Program
{
    public static void Main()
    {
        using (var db = new LearningContext())
        {
            db.Database.Migrate();
        }

        Console.WriteLine("=== Create ===");
        AddInstructor();
        AddCourse(1, 3);
        AddCourse(1, 99);
        AddStudents();
        EnrollStudent(3, 1);
        EnrollStudent(3, 1);
        EnrollStudent(3, 3);
        EnrollStudent(50, 1);

        Console.WriteLine();
        Console.WriteLine("=== Read ===");
        FindCourse(1, "C# Fundamentals");
        FindCourse(99, "Unknown Course");
        FilterCourses(400m, 1300m);
        PrintSubCategories(1);
        PrintTopLevelCategories();
        PrintCourseRoster(1);

        Console.WriteLine();
        Console.WriteLine("=== Update ===");
        ChangePrice(2, 650m);
        UpdateProgress(2, 1, 75);
        UpdateProgress(2, 1, 100);
        UpdateProgress(2, 1, 150);
        PublishCourse(3);

        Console.WriteLine();
        Console.WriteLine("=== Delete ===");
        Unenroll(1, 2);
        Unenroll(1, 2);
        DeleteCategoryUnsafe(1);
        DeleteCategorySafe(1);
        DeleteCategorySafe(5);
        DeleteCourse(1);
    }

    static void AddInstructor()
    {
        using var db = new LearningContext();
        var instructor = new Instructor
        {
            FullName = "Laila Nabil",
            Email = $"laila.{Guid.NewGuid():N}@learn.com",
            Bio = "Data and cloud instructor",
            JoinedDate = DateTime.Today
        };
        db.Instructors.Add(instructor);
        db.SaveChanges();
        Console.WriteLine($"Instructor added with Id = {instructor.Id}");
    }

    static void AddCourse(int instructorId, int categoryId)
    {
        using var db = new LearningContext();
        if (!db.Instructors.Any(i => i.Id == instructorId))
        {
            Console.WriteLine($"Cannot add course: instructor {instructorId} does not exist.");
            return;
        }
        if (!db.Categories.Any(c => c.Id == categoryId))
        {
            Console.WriteLine($"Cannot add course: category {categoryId} does not exist.");
            return;
        }

        var course = new Course
        {
            Title = "Web API with ASP.NET Core",
            Description = "Build REST APIs",
            Price = 900m,
            Level = CourseLevel.Intermediate,
            InstructorId = instructorId,
            CategoryId = categoryId
        };
        db.Courses.Add(course);
        db.SaveChanges();
        Console.WriteLine($"Course added with Id = {course.Id}");
    }

    static void AddStudents()
    {
        using var db = new LearningContext();
        var suffix = Guid.NewGuid().ToString("N").Substring(0, 8);
        var students = new List<Student>
        {
            new Student { FullName = "Nada Mostafa", Email = $"nada.{suffix}@mail.com", DateOfBirth = new DateTime(2002, 1, 9) },
            new Student { FullName = "Youssef Tarek", Email = $"youssef.{suffix}@mail.com", DateOfBirth = new DateTime(2000, 6, 25) },
            new Student { FullName = "Hana Ibrahim", Email = $"hana.{suffix}@mail.com", DateOfBirth = new DateTime(2003, 11, 30) }
        };
        db.Students.AddRange(students);
        db.SaveChanges();
        Console.WriteLine("Students added with Ids: " + string.Join(", ", students.Select(s => s.Id)));
    }

    static void EnrollStudent(int studentId, int courseId)
    {
        using var db = new LearningContext();
        var student = db.Students.Find(studentId);
        if (student == null)
        {
            Console.WriteLine($"Enrollment refused: student {studentId} does not exist.");
            return;
        }
        var course = db.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"Enrollment refused: course {courseId} does not exist.");
            return;
        }
        if (!course.IsPublished)
        {
            Console.WriteLine($"Enrollment refused: course '{course.Title}' is not published.");
            return;
        }
        if (db.Enrollments.Any(e => e.StudentId == studentId && e.CourseId == courseId))
        {
            Console.WriteLine($"Enrollment refused: {student.FullName} is already enrolled in '{course.Title}'.");
            return;
        }

        db.Enrollments.Add(new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrollmentDate = DateTime.Today,
            Progress = 0,
            Status = EnrollmentStatus.Active
        });
        db.SaveChanges();
        Console.WriteLine($"{student.FullName} enrolled in '{course.Title}'.");
    }

    static void FindCourse(int id, string title)
    {
        using var db = new LearningContext();
        var byId = db.Courses.Find(id);
        Console.WriteLine(byId == null ? $"Course with Id {id}: not found" : $"Course with Id {id}: {byId.Title}");

        var byTitle = db.Courses.FirstOrDefault(c => c.Title == title);
        Console.WriteLine(byTitle == null ? $"Course titled '{title}': not found" : $"Course titled '{title}': Id {byTitle.Id}");
    }

    static void FilterCourses(decimal min, decimal max)
    {
        using var db = new LearningContext();
        var courses = db.Courses
            .Where(c => c.Price >= min && c.Price <= max)
            .OrderByDescending(c => c.Price)
            .Select(c => new { c.Title, c.Level, c.Price })
            .ToList();

        Console.WriteLine($"Courses priced between {min} and {max}:");
        foreach (var c in courses)
            Console.WriteLine($"  {c.Title} | {c.Level} | {c.Price:F2}");
    }

    static void PrintSubCategories(int parentId)
    {
        using var db = new LearningContext();
        var subCategories = db.Categories.Where(c => c.ParentCategoryId == parentId).ToList();
        Console.WriteLine($"Sub-categories of category {parentId}:");
        if (subCategories.Count == 0)
            Console.WriteLine("  none");
        foreach (var c in subCategories)
            Console.WriteLine($"  {c.Id}: {c.Name}");
    }

    static void PrintTopLevelCategories()
    {
        using var db = new LearningContext();
        var topLevel = db.Categories.Where(c => c.ParentCategoryId == null).ToList();
        Console.WriteLine("Top-level categories:");
        foreach (var c in topLevel)
            Console.WriteLine($"  {c.Id}: {c.Name}");
    }

    static void PrintCourseRoster(int courseId)
    {
        using var db = new LearningContext();
        var course = db.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"Course {courseId} not found.");
            return;
        }

        var studentIds = db.Enrollments
            .Where(e => e.CourseId == courseId)
            .Select(e => e.StudentId)
            .ToList();
        var names = db.Students
            .Where(s => studentIds.Contains(s.Id))
            .Select(s => s.FullName)
            .ToList();

        Console.WriteLine($"'{course.Title}' has {studentIds.Count} enrolled students:");
        foreach (var name in names)
            Console.WriteLine($"  {name}");
    }

    static void ChangePrice(int courseId, decimal newPrice)
    {
        using var db = new LearningContext();
        var course = db.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"Course {courseId} not found.");
            return;
        }
        if (newPrice < 0)
        {
            Console.WriteLine("Price cannot be negative.");
            return;
        }

        var oldPrice = course.Price;
        course.Price = newPrice;
        db.SaveChanges();
        Console.WriteLine($"Price of '{course.Title}' changed from {oldPrice:F2} to {newPrice:F2}.");
    }

    static void UpdateProgress(int studentId, int courseId, int progress)
    {
        using var db = new LearningContext();
        if (progress < 0 || progress > 100)
        {
            Console.WriteLine($"Progress {progress} rejected: it must be between 0 and 100.");
            return;
        }

        var enrollment = db.Enrollments.Find(studentId, courseId);
        if (enrollment == null)
        {
            Console.WriteLine($"No enrollment found for student {studentId} in course {courseId}.");
            return;
        }

        enrollment.Progress = progress;
        if (progress == 100)
            enrollment.Status = EnrollmentStatus.Completed;
        db.SaveChanges();
        Console.WriteLine($"Progress updated to {progress}% (status: {enrollment.Status}).");
    }

    static void PublishCourse(int courseId)
    {
        using var db = new LearningContext();
        var course = db.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"Course {courseId} not found.");
            return;
        }

        course.IsPublished = true;
        course.PublishedDate = DateTime.Today;
        db.SaveChanges();
        Console.WriteLine($"Course '{course.Title}' published on {course.PublishedDate:yyyy-MM-dd}.");
    }

    static void Unenroll(int studentId, int courseId)
    {
        using var db = new LearningContext();
        var enrollment = db.Enrollments.Find(studentId, courseId);
        if (enrollment == null)
        {
            Console.WriteLine($"No enrollment found for student {studentId} in course {courseId}.");
            return;
        }

        db.Enrollments.Remove(enrollment);
        db.SaveChanges();
        Console.WriteLine($"Student {studentId} unenrolled from course {courseId}.");
    }

    static void DeleteCategoryUnsafe(int categoryId)
    {
        using var db = new LearningContext();
        var category = db.Categories.Find(categoryId);
        if (category == null)
        {
            Console.WriteLine($"Category {categoryId} not found.");
            return;
        }

        try
        {
            db.Categories.Remove(category);
            db.SaveChanges();
            Console.WriteLine($"Category '{category.Name}' deleted.");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Delete failed: {ex.InnerException?.Message ?? ex.Message}");
        }
    }

    static void DeleteCategorySafe(int categoryId)
    {
        using var db = new LearningContext();
        var category = db.Categories.Find(categoryId);
        if (category == null)
        {
            Console.WriteLine($"Category {categoryId} not found.");
            return;
        }
        if (db.Categories.Any(c => c.ParentCategoryId == categoryId))
        {
            Console.WriteLine($"Category '{category.Name}' still has sub-categories and was not deleted.");
            return;
        }
        if (db.Courses.Any(c => c.CategoryId == categoryId))
        {
            Console.WriteLine($"Category '{category.Name}' still has courses and was not deleted.");
            return;
        }

        db.Categories.Remove(category);
        db.SaveChanges();
        Console.WriteLine($"Category '{category.Name}' deleted.");
    }

    static void DeleteCourse(int courseId)
    {
        using var db = new LearningContext();
        var course = db.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"Course {courseId} not found.");
            return;
        }

        var before = db.Enrollments.Count(e => e.CourseId == courseId);
        Console.WriteLine($"Enrollments of '{course.Title}' before delete: {before}");

        db.Courses.Remove(course);
        db.SaveChanges();

        // The relationship between Course and Enrollment uses DeleteBehavior.Cascade,
        // so SQL Server deletes the enrollments of the course together with the course.
        var after = db.Enrollments.Count(e => e.CourseId == courseId);
        Console.WriteLine($"Enrollments of course {courseId} after delete: {after}");
    }
}
