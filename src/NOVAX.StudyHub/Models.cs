using System;
using System.Collections.Generic;

namespace NOVAX.StudyHub
{
    public sealed class AppData
    {
        public List<TaskItem> Tasks { get; set; } = new List<TaskItem>();
        public List<NoteItem> Notes { get; set; } = new List<NoteItem>();
        public List<FlashCard> Cards { get; set; } = new List<FlashCard>();
        public List<ScheduleItem> Schedule { get; set; } = new List<ScheduleItem>();
        public List<FocusSession> FocusSessions { get; set; } = new List<FocusSession>();
    }

    public sealed class TaskItem
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Subject { get; set; }
        public DateTime DueDate { get; set; }
        public string Priority { get; set; }
        public string Details { get; set; }
        public bool Completed { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public sealed class NoteItem
    {
        public string Id { get; set; }
        public string Subject { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public sealed class FlashCard
    {
        public string Id { get; set; }
        public string Subject { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }

    public sealed class ScheduleItem
    {
        public string Id { get; set; }
        public string Day { get; set; }
        public string Time { get; set; }
        public string Subject { get; set; }
        public string Room { get; set; }
    }

    public sealed class FocusSession
    {
        public DateTime FinishedAt { get; set; }
        public int Minutes { get; set; }
    }
}