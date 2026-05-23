using System;
using System.Collections.Generic;
using System.Linq;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Group { get; set; }

    public Student(int id, string name, string group)
    {
        Id = id;
        Name = name;
        Group = group;
    }

    public override bool Equals(object obj)
    {
        return obj is Student student && Id == student.Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}

    public class CourseProgress
{
    public string CourseName { get; set; }
    public double CurrentScore { get; set; }
    public int CompletedTopics { get; set; }
    public string CurrentTopic { get; set; }

    public CourseProgress(string courseName, double score, int completed, string currentTopic)
    {
        CourseName = courseName;
        CurrentScore = score;
        CompletedTopics = completed;
        CurrentTopic = currentTopic;
    }
}