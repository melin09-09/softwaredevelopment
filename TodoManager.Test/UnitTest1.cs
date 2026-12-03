using System.Text.Json;
using TodoManager2409;

namespace TodoManager.Test
{
    [TestFixture]
    internal class TodoItemTest
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            Assert.Pass();
        }

        [TestCase(-1, true, true)]
        [TestCase(-1, false, false)]
        [TestCase(1, false, false)]
        [TestCase(1, true, true)]
        [TestCase(0, false, false)]
        [TestCase(0, true, true)]

        public void Deserialize_WithDifferentDueDates_PreservesCompletionStatus(
            int dayFromToday,
            bool savedStatus,
            bool expectedStatus
            )
        {
            DateTime dueDate = DateTime.Today.AddDays(dayFromToday);

            string json = JsonSerializer.Serialize(new
            {
                Id = 1,
                Title = "Учебна задача",
                Description = "Подготовка за контролно",
                DueDate = dueDate,
                IsCompleted = savedStatus
            });

            Zadacha? todo = JsonSerializer.Deserialize<Zadacha>(json);

            Assert.That(todo, Is.Not.Null);
            Assert.That(todo!.IsCompleted, Is.EqualTo(expectedStatus));
            Assert.That(todo.Date, Is.EqualTo(dueDate));

        }

    }
}