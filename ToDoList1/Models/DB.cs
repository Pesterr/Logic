using Microsoft.Maui.Storage;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace ToDoList1.Models
{
    public class DB
    {
        private List<Project> projects = new();
        private List<Tasks> tasks = new();
        private List<Tag> tags = new();
        private List<PodTasks> podTasks = new();
        private List<User> users = new();

        public async Task LoadAllAsync()
        {
            await LoadTagsAsync(); 
            await LoadProjectsAsync();
            await LoadTasksAsync();
            await LoadPodTasksAsync();
        }

        #region Projects
        public async Task LoadProjectsAsync()
        {
            await Task.Delay(100);
            string projectFile = Path.Combine(FileSystem.AppDataDirectory, "projects.json");
            if (File.Exists(projectFile))
            {
                string json = await File.ReadAllTextAsync(projectFile);
                var loadedProjects = JsonSerializer.Deserialize<List<Project>>(json) ?? new List<Project>();
                projects.Clear();
                projects.AddRange(loadedProjects);

                await LoadTagsForProjects();
            }
        }

        private async Task LoadTagsForProjects()
        {
            await LoadTagsAsync();

            foreach (var project in projects)
            {
                if (project.TagId.HasValue)
                {
                    var tag = tags.FirstOrDefault(t => t.Id == project.TagId.Value);
                    if (tag != null)
                    {
                        project.TagName = tag.Name;
                        project.TagColor = tag.Color;
                    }
                }
            }
        }

        public async Task SaveProjectsAsync()
        {
            await Task.Delay(100);
            string projectFile = Path.Combine(FileSystem.AppDataDirectory, "projects.json");

            var projectsToSave = projects.Select(p => new Project
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                TagId = p.TagId
            }).ToList();

            string projectsJson = JsonSerializer.Serialize(projectsToSave);
            await File.WriteAllTextAsync(projectFile, projectsJson);
        }

        public async Task<List<Project>> GetProjectsAsync()
        {
            await Task.Delay(100);
            return projects.ToList();
        }

        public async Task<Project?> GetProjectByIdAsync(int id)
        {
            await Task.Delay(100);
            return projects.FirstOrDefault(p => p.Id == id);
        }

        public async Task AddProjectsAsync(Project project)
        {
            await Task.Delay(100);
            projects.Add(project);
            await SaveProjectsAsync();
        }

        public async Task UpdateProjectAsync(Project project)
        {
            await Task.Delay(100);
            await LoadProjectsAsync();
            var index = projects.FindIndex(p => p.Id == project.Id);
            if (index == -1)
                throw new ArgumentException("Проект не найден");

            projects[index] = project;
            await SaveProjectsAsync();
        }

        public async Task DeleteProjectAsync(int projectId)
        {
            await Task.Delay(100);
            await LoadProjectsAsync();
            await LoadTasksAsync();

            if (tasks.Any(t => t.ProjectId == projectId))
            {
                throw new InvalidOperationException("У проекта есть задачи. Сначала удалите задачи.");
            }
            else
            {
                projects.RemoveAll(p => p.Id == projectId);
                await SaveProjectsAsync();
            }
        }

        public async Task<int> GetNextProjectIdAsync()
        {
            await Task.Delay(100);
            await LoadProjectsAsync();
            return projects.Count > 0 ? projects.Max(p => p.Id) + 1 : 1;
        }

        public async Task UpdateProjectTagAsync(int projectId, int? tagId)
        {
            await Task.Delay(100);
            await LoadProjectsAsync();
            await LoadTagsAsync();

            var project = projects.FirstOrDefault(p => p.Id == projectId);
            if (project == null)
                throw new ArgumentException("Проект не найден");

            project.TagId = tagId;

            if (tagId.HasValue)
            {
                var tag = tags.FirstOrDefault(t => t.Id == tagId.Value);
                if (tag != null)
                {
                    project.TagName = tag.Name;
                    project.TagColor = tag.Color;
                }
            }
            else
            {
                project.TagName = null;
                project.TagColor = null;
            }

            await SaveProjectsAsync();
        }
        #endregion

        #region Tasks
        public async Task LoadTasksAsync()
        {
            await Task.Delay(100);
            string taskFile = Path.Combine(FileSystem.AppDataDirectory, "tasks.json");
            if (File.Exists(taskFile))
            {
                string json = await File.ReadAllTextAsync(taskFile);
                var loadedTasks = JsonSerializer.Deserialize<List<Tasks>>(json) ?? new List<Tasks>();
                tasks.Clear();
                tasks.AddRange(loadedTasks);
            }
        }

        public async Task SaveTasksAsync()
        {
            await Task.Delay(100);
            string taskFile = Path.Combine(FileSystem.AppDataDirectory, "tasks.json");
            string tasksJson = JsonSerializer.Serialize(tasks);
            await File.WriteAllTextAsync(taskFile, tasksJson);
        }

        public async Task<ObservableCollection<Tasks>> GetTasksAsync()
        {
            await Task.Delay(100);
            await LoadTasksAsync();
            return new ObservableCollection<Tasks>(tasks);
        }

        public async Task<Tasks?> GetTaskByIdAsync(int id)
        {
            await Task.Delay(100);
            await LoadTasksAsync();
            return tasks.FirstOrDefault(t => t.Id == id);
        }

        public async Task AddTaskAsync(Tasks task)
        {
            await Task.Delay(100);
            tasks.Add(task);
            await SaveTasksAsync();
        }

        public async Task UpdateTaskAsync(Tasks task)
        {
            await Task.Delay(100);
            await LoadTasksAsync();
            var index = tasks.FindIndex(t => t.Id == task.Id);
            if (index == -1)
                throw new ArgumentException("Задача не найдена");

            tasks[index] = task;
            await SaveTasksAsync();
        }

        public async Task DeleteTaskAsync(int taskId)
        {
            await Task.Delay(100);
            await LoadTasksAsync();

            var taskToRemove = tasks.FirstOrDefault(t => t.Id == taskId);
            if (taskToRemove != null)
            {
                tasks.Remove(taskToRemove);
                await SaveTasksAsync();
            }
        }

        public async Task<int> GetNextTaskIdAsync()
        {
            await Task.Delay(100);
            await LoadTasksAsync();
            return tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1;
        }
        #endregion

        #region Tags
        public async Task LoadTagsAsync()
        {
            await Task.Delay(100);
            string tagsFile = Path.Combine(FileSystem.AppDataDirectory, "tags.json");
            if (File.Exists(tagsFile))
            {
                string json = await File.ReadAllTextAsync(tagsFile);
                var loadedTags = JsonSerializer.Deserialize<List<Tag>>(json) ?? new List<Tag>();
                tags.Clear();
                tags.AddRange(loadedTags);
            }
        }

        public async Task SaveTagsAsync()
        {
            await Task.Delay(100);
            string tagsFile = Path.Combine(FileSystem.AppDataDirectory, "tags.json");
            string tagsJson = JsonSerializer.Serialize(tags);
            await File.WriteAllTextAsync(tagsFile, tagsJson);
        }

        public async Task<List<Tag>> GetTagsAsync()
        {
            await LoadTagsAsync();
            return tags.ToList();
        }

        public async Task AddTagAsync(Tag tag)
        {
            await Task.Delay(100);
            tags.Add(tag);
            await SaveTagsAsync();
        }

        public async Task DeleteTagAsync(int tagId)
        {
            await Task.Delay(100);
            await LoadTagsAsync();
            var tag = tags.FirstOrDefault(t => t.Id == tagId);
            if (tag != null)
            {
                tags.Remove(tag);
                await SaveTagsAsync();

                // Также удаляем тег из всех проектов
                await LoadProjectsAsync();
                foreach (var project in projects.Where(p => p.TagId == tagId))
                {
                    project.TagId = null;
                    project.TagName = null;
                    project.TagColor = null;
                }
                await SaveProjectsAsync();
            }
        }
        #endregion

        #region PodTasks
        public async Task LoadPodTasksAsync()
        {
            await Task.Delay(100);
            string podTasksFile = Path.Combine(FileSystem.AppDataDirectory, "podtasks.json");
            if (File.Exists(podTasksFile))
            {
                string json = await File.ReadAllTextAsync(podTasksFile);
                var loadedPodTasks = JsonSerializer.Deserialize<List<PodTasks>>(json) ?? new List<PodTasks>();
                podTasks.Clear();
                podTasks.AddRange(loadedPodTasks);
            }
        }

        public async Task SavePodTasksAsync()
        {
            await Task.Delay(100);
            string podTasksFile = Path.Combine(FileSystem.AppDataDirectory, "podtasks.json");
            string podTasksJson = JsonSerializer.Serialize(podTasks);
            await File.WriteAllTextAsync(podTasksFile, podTasksJson);
        }

        public async Task AddPodTaskAsync(PodTasks podTask)
        {
            await Task.Delay(100);
            podTasks.Add(podTask);
            await SavePodTasksAsync();
        }

        public async Task<List<PodTasks>> GetPodTasksByTaskAsync(int taskId)
        {
            await LoadPodTasksAsync();
            return podTasks.Where(pt => pt.TaskId == taskId).ToList();
        }

        public async Task DeletePodTaskAsync(int podTaskId)
        {
            await Task.Delay(100);
            await LoadPodTasksAsync();
            var podTask = podTasks.FirstOrDefault(pt => pt.Id == podTaskId);
            if (podTask != null)
            {
                podTasks.Remove(podTask);
                await SavePodTasksAsync();
            }
        }
        #endregion

        #region Users
        public async Task LoadUsersAsync()
        {
            await Task.Delay(100);
            string userFile = Path.Combine(FileSystem.AppDataDirectory, "users.json");
            if (File.Exists(userFile))
            {
                string json = await File.ReadAllTextAsync(userFile);
                var loader = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
                users.Clear();
                users.AddRange(loader);
            }
        }
        public async Task SaveUsersAsync()
        {
            await Task.Delay(100);
            string userFile = Path.Combine(FileSystem.AppDataDirectory, "users.json");
            string json = JsonSerializer.Serialize(users);
            await File.WriteAllTextAsync(userFile, json);
        }
        public async Task<bool> ValidateUserAsync(string login, string password)
        {
            await LoadUsersAsync();
            return users.Any(u => u.Login == login && u.Password == password);
        }

        public async Task CreateNewUserAsync()
        {
            await LoadUsersAsync();
        }
        #endregion
    }
}