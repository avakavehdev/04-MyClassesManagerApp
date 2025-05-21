using MCM_Core.Data.Repository.Interface;
using MCM_Core.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCM_Core.Data.Repository
{
    public class RepositoryFacade
    {
        public IClassRepository Class { get; }
        public IClassDayRepository ClassDay { get; }
        public ISessionRepository Session { get; }
        public ITeacherRepository Teacher { get; }
        public INoteRepository Note { get; }



        public RepositoryFacade(
            IClassRepository classRepository,
            IClassDayRepository classDayRepository,
            ITeacherRepository teacherRepository,
            ISessionRepository sessionRepository,
            INoteRepository noteRepository)
        {
            Class = classRepository;
            ClassDay = classDayRepository;
            Session = sessionRepository;
            Teacher = teacherRepository;
            Note = noteRepository;
        }
    }
}
