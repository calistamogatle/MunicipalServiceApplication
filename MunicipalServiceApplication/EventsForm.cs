using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace MunicipalServiceApplication
{
    public partial class EventsForm : Form
    {
        private Dictionary<string, List<Event>> eventsByCategory;
        private Queue<Event> upcomingEvents;
        private HashSet<string> categories;
        private List<string> userSearchHistory;

        public EventsForm()
        {
            InitializeComponent();
            LoadEvents();
            DisplayEvents();
        }

        private void LoadEvents()
        {
            // Setup collections
            eventsByCategory = new Dictionary<string, List<Event>>();
            upcomingEvents = new Queue<Event>();
            categories = new HashSet<string>();
            userSearchHistory = new List<string>();

            // Events
            AddEvent("Community Clean-up", "Sanitation", new DateTime(2025, 11, 3));
            AddEvent("Electricity Awareness Workshop", "Utilities", new DateTime(2025, 11, 5));
            AddEvent("Road Maintenance Update", "Roads", new DateTime(2025, 11, 10));
            AddEvent("Water Supply Meeting", "Utilities", new DateTime(2025, 10, 15));
           
        }

        private void AddEvent(string name, string category, DateTime date)
        {
            Event newEvent = new Event { Name = name, Category = category, Date = date };

            if (!eventsByCategory.ContainsKey(category))
                eventsByCategory[category] = new List<Event>();

            eventsByCategory[category].Add(newEvent);
            upcomingEvents.Enqueue(newEvent);
            categories.Add(category);
        }

        private void DisplayEvents()
        {
            lstEvents.Items.Clear();
            foreach (var ev in upcomingEvents)
            {
                lstEvents.Items.Add($"{ev.Date.ToShortDateString()} - {ev.Name} ({ev.Category})");
            }
        }

       private void btnSearch_Click(object sender, EventArgs e)
{
    string keyword = txtSearch.Text.ToLower();
    userSearchHistory.Add(keyword);

    var results = eventsByCategory
        .SelectMany(c => c.Value)
        .Where(ev => ev.Name.ToLower().Contains(keyword) || ev.Category.ToLower().Contains(keyword))
        .ToList();

    lstEvents.Items.Clear();
    foreach (var ev in results)
    {
        lstEvents.Items.Add($"{ev.Date:dd MMM yyyy} - {ev.Name} ({ev.Category})");
    }

    // ✅ Call recommendation after showing search results
    ShowRecommendation();
}



        private void ShowRecommendation()
        {
            if (userSearchHistory.Count > 0)
            {
                string lastSearch = userSearchHistory.Last();

                // Find a related event in the same category
                var related = eventsByCategory
                    .SelectMany(c => c.Value)
                    .Where(ev => ev.Category.ToLower().Contains(lastSearch) || ev.Name.ToLower().Contains(lastSearch))
                    .OrderBy(ev => ev.Date)
                    .FirstOrDefault();

                if (related != null)
                {
                    txtRecommendation.Text = $"{related.Name} on {related.Date:dd MMM yyyy} ({related.Category})";
                }
                else
                {
                    txtRecommendation.Text = "No related events available.";
                }
            }
            else
            {
                txtRecommendation.Text = "";
            }
        }



        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }
    }

    public class Event
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
    }
 }
