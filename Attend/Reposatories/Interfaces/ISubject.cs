using Attend.Models;

namespace Attend.Reposatories.Interfaces
{
    public interface ISubject
    {
        public List<Subject> GetAllSubjects();
        public Subject GetSubjectById(int id);
        public void AddSubject(Subject subject);
        public void UpdateSubject(Subject subject);
        public void DeleteSubject(int id);


        public void Save();
    }
}
