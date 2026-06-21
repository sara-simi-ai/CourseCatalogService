using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Driver;
using CourseCatalogService.Data;
using CourseCatalogService.Interfaces;
using CourseCatalogService.Models;

namespace CourseCatalogService.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly MongoDbContext _context;

        public CourseRepository(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Course>> GetAllCoursesAsync()
        {
            return await _context.Courses.Find(_ => true).ToListAsync();
        }

        public async Task<IEnumerable<Course>> GetAvailableCoursesAsync()
        {
            var now = DateTime.Now;
            return await _context.Courses
                .Find(c => c.RegistrationDeadline > now && c.PlacesLeft > 0)
                .ToListAsync();
        }

        public async Task<Course?> GetCourseByIdAsync(Guid id)
        {
            return await _context.Courses.Find(c => c.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Course?> GetCourseWithEmployeesAsync(Guid id)
        {
            // ישות Employee מנוהלת ב-CapacityAndCreditService, לכן המתודה מחזירה את הקורס בלבד לטובת תאימות פונקציונלית
            return await _context.Courses.Find(c => c.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Course> CreateCourseAsync(Course course)
        {
            await _context.Courses.InsertOneAsync(course);
            return course;
        }

        public async Task<Course?> UpdateCourseAsync(Course course)
        {
            var result = await _context.Courses.ReplaceOneAsync(c => c.Id == course.Id, course);
            return result.MatchedCount > 0 ? course : null;
        }

        public async Task<bool> DeleteCourseAsync(Guid id)
        {
            var result = await _context.Courses.DeleteOneAsync(c => c.Id == id);
            return result.DeletedCount > 0;
        }
    }
}