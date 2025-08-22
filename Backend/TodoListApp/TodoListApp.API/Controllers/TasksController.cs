using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.API.Data;
using TodoListApp.Domain;
namespace TodoListApp.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class TasksController : ControllerBase
	{
		private readonly AppDbContext _context;

		public TasksController(AppDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks()
		{
			return await _context.Tasks
				.OrderByDescending(t => t.CreatedAt)
				.ToListAsync();
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<TaskItem>> GetTask(int id)
		{
			var task = await _context.Tasks.FindAsync(id);

			if (task == null)
			{
				return NotFound();
			}

			return task;
		}

		[HttpPost]
		public async Task<ActionResult<TaskItem>> CreateTask(TaskItem task)
		{
			task.CreatedAt = DateTime.UtcNow;
			_context.Tasks.Add(task);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateTask(int id, TaskItem task)
		{
			if (id != task.Id)
			{
				return BadRequest();
			}

			var existingTask = await _context.Tasks.FindAsync(id);
			if (existingTask == null)
			{
				return NotFound();
			}

			existingTask.Title = task.Title;
			existingTask.Description = task.Description;
			existingTask.Priority = task.Priority;
			existingTask.IsCompleted = task.IsCompleted;

			if (task.IsCompleted && existingTask.CompletedAt == null)
			{
				existingTask.CompletedAt = DateTime.UtcNow;
			}
			else if (!task.IsCompleted)
			{
				existingTask.CompletedAt = null;
			}

			await _context.SaveChangesAsync();

			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteTask(int id)
		{
			var task = await _context.Tasks.FindAsync(id);
			if (task == null)
			{
				return NotFound();
			}

			_context.Tasks.Remove(task);
			await _context.SaveChangesAsync();

			return NoContent();
		}

		[HttpGet("statistics")]
		public async Task<ActionResult<object>> GetStatistics()
		{
			var totalTasks = await _context.Tasks.CountAsync();
			var completedTasks = await _context.Tasks.CountAsync(t => t.IsCompleted);
			var pendingTasks = totalTasks - completedTasks;

			return new
			{
				TotalTasks = totalTasks,
				CompletedTasks = completedTasks,
				PendingTasks = pendingTasks,
				CompletionRate = totalTasks > 0 ? (double)completedTasks / totalTasks * 100 : 0
			};
		}
	}
}
