public class CourseManager
{

    private Dictionary<Student, List<CourseProgress>> _repository = new Dictionary<Student, List<CourseProgress>>();


    public void AddOrUpdateStudent(Student student)
    {
        if (!_repository.ContainsKey(student))
        {
            _repository[student] = new List<CourseProgress>();
            Console.WriteLine($"Student {student.Name} added.");
        }
        else
        {

            var existingStudent = _repository.Keys.First(s => s.Id == student.Id);
            existingStudent.Name = student.Name;
            existingStudent.Group = student.Group;
            Console.WriteLine($"Data for student with ID {student.Id} updated.");
        }
    }

    public void AddOrUpdateProgress(int studentId, CourseProgress progress)
    {
        var student = _repository.Keys.FirstOrDefault(s => s.Id == studentId);
        if (student == null)
        {
            Console.WriteLine("Student with that ID not found!");
            return;
        }

        var courseList = _repository[student];
        var existingCourse = courseList.FirstOrDefault(c => c.CourseName == progress.CourseName);

        if (existingCourse == null)
        {
            courseList.Add(progress);
            Console.WriteLine($"Course '{progress.CourseName}' added for {student.Name}.");
        }
        else
        {
            existingCourse.CurrentScore = progress.CurrentScore;
            existingCourse.CompletedTopics = progress.CompletedTopics;
            existingCourse.CurrentTopic = progress.CurrentTopic;
            Console.WriteLine($"Progress for course '{progress.CourseName}' for {student.Name} updated.");
        }
    }

    public void FilterByGroup(string group)
    {
        var result = _repository.Where(pair => pair.Key.Group == group);
        PrintResults($"Students in group {group}:", result);
    }

    public void FilterByMinScore(double minScore)
    {
        var result = _repository.Where(pair => pair.Value.Any(c => c.CurrentScore >= minScore));
        PrintResults($"Students with score >= {minScore}:", result);
    }

    public void SortByAverageScore()
    {
        var sorted = _repository.OrderByDescending(pair =>
            pair.Value.Count > 0 ? pair.Value.Average(c => c.CurrentScore) : 0
        );

        Console.WriteLine("\n--- Rating students by average score ---");
        foreach (var pair in sorted)
        {
            double avg = pair.Value.Count > 0 ? pair.Value.Average(c => c.CurrentScore) : 0;
            Console.WriteLine($"{pair.Key.Name} (Group: {pair.Key.Group}) — Average Score: {avg:F1}");
        }
    }


    private void PrintResults(string title, IEnumerable<KeyValuePair<Student, List<CourseProgress>>> data)
    {
        Console.WriteLine($"\n--- {title} ---");
        foreach (var pair in data)
        {
            Console.WriteLine($"[{pair.Key.Id}] {pair.Key.Name} ({pair.Key.Group})");
            foreach (var course in pair.Value)
            {
                Console.WriteLine($"  -> {course.CourseName}: {course.CurrentScore} points, Topic: {course.CurrentTopic} (Completed Topics: {course.CompletedTopics})");
            }
        }
    }
}