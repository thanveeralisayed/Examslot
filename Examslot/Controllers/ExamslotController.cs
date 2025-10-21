using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Examslot.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExamslotController : ControllerBase
    {
        static private List<Course> courses = new List<Course>
        {
            new Course
            {
                id = 1,
                name = "AWS Cloud Practitioner",
                description = "Foundational course for understanding AWS cloud concepts, core services, security, pricing, and support. Ideal for beginners and non-technical professionals.",
                fees = 8000
            },
            new Course
            {
                id = 2,
                name = "Python for Data Science",
                description = "Learn Python programming with a focus on data analysis, visualization, and machine learning using libraries like Pandas, NumPy, and Scikit-learn.",
                fees = 4999
            },
            new Course
            {
                id = 3,
                name = "Web Development Bootcamp",
                description = "Comprehensive training in HTML, CSS, JavaScript, and modern frameworks like React and Node.js. Includes hands-on projects and deployment.",
                fees = 6999
            },
            new Course
            {
                id = 4,
                name = "Digital Marketing Essentials",
                description = "Covers SEO, SEM, social media marketing, email campaigns, and analytics. Perfect for aspiring marketers and entrepreneurs.",
                fees = 3999
            },
            new Course
            {
                id = 5,
                name = "Cybersecurity Fundamentals",
                description = "Introduction to cybersecurity principles, threat analysis, network security, and ethical hacking. Suitable for IT professionals and students.",
                fees = 5999
            }
            };


        [HttpGet]
        public ActionResult<List<Course>>GetCourses()
        {
            return Ok(courses);
        }

        [HttpGet]
        [Route("{id}")]
        public ActionResult<Course> GetCourse(int id) 
        {
            var course = courses.FirstOrDefault(c=>c.id == id);
            if (course == null)
                return Ok(null);
            return Ok(course);
        }

        [HttpPost]
        public ActionResult <Course> AddCourse(Course course)
        {
            if (course == null)
                return BadRequest();

            course.id = courses.Max(c => c.id);
            courses.Add(course);
            return CreatedAtAction(nameof(AddCourse), course);
        }


        [HttpPost]
        public IActionResult UpdateCourse(int id, Course ucourse)
        {
            var course = courses.FirstOrDefault(x=>x.id==id);
            if(course == null)
                return NotFound();
            course.name = ucourse.name;
            course.description = ucourse.description;

            return Ok(course);
        }


    }
}

