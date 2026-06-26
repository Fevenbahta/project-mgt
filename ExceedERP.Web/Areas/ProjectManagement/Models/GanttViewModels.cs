using System;
using Kendo.Mvc.UI;
using ExceedERP.Core.Domain.ProjectManagement;

namespace ExceedERP.Web.Areas.ProjectManagement.Models
{

    public class GanttTaskViewModel : IGanttTask
    {

        public int Id { get; set; }

        public int? ParentId { get; set; }

        public string Title { get; set; }


        // Must stay DateTime because IGanttTask requires DateTime
        public DateTime Start { get; set; }

        public DateTime End { get; set; }


        public decimal PercentComplete { get; set; }


        public bool Summary { get; set; }

        public bool Expanded { get; set; }

        public int OrderId { get; set; }



        // Extra business fields

        public int ProjectInfoId { get; set; }

        public int? WbsElementId { get; set; }

        public ScheduleActivityStatus Status { get; set; }

        public bool IsMilestone { get; set; }





        public static GanttTaskViewModel FromEntity(ScheduleActivity a)
        {

            return new GanttTaskViewModel
            {

                Id = a.ScheduleActivityId,


                ParentId = a.ParentScheduleActivityId,


                Title = a.ActivityName,



                // Prevent null/invalid dates reaching Kendo

                Start = a.PlannedStartDate == default(DateTime)
                    ? DateTime.Now
                    : a.PlannedStartDate,



                End = a.PlannedEndDate == default(DateTime)
                    ? DateTime.Now.AddDays(1)
                    : a.PlannedEndDate,



                // Kendo expects 0 - 1

                PercentComplete = a.PercentComplete / 100m,



                Summary = false,


                Expanded = true,


                OrderId = a.OrderId,



                ProjectInfoId = a.ProjectInfoId,


                WbsElementId = a.WbsElementId,


                Status = a.Status,


                IsMilestone = a.IsMilestone

            };

        }





        public ScheduleActivity ToEntity(ScheduleActivity existing)
        {

            existing.ScheduleActivityId = Id;


            existing.ParentScheduleActivityId =
                ParentId > 0 ? ParentId : null;



            existing.ActivityName = Title;



            existing.PlannedStartDate = Start;


            existing.PlannedEndDate = End;



            // Convert Kendo 0-1 back to percentage

            existing.PercentComplete =
                (int)Math.Round(PercentComplete * 100);



            existing.OrderId = OrderId;



            existing.ProjectInfoId = ProjectInfoId;


            existing.WbsElementId = WbsElementId;


            existing.Status = Status;


            existing.IsMilestone = IsMilestone;



            return existing;

        }

    }





    public class GanttDependencyViewModel : IGanttDependency
    {


        public int Id { get; set; }


        public int PredecessorId { get; set; }


        public int SuccessorId { get; set; }



        public Kendo.Mvc.UI.DependencyType Type { get; set; }



        public int ProjectInfoId { get; set; }





        public static GanttDependencyViewModel FromEntity(
            ScheduleDependency d)
        {

            return new GanttDependencyViewModel
            {

                Id = d.ScheduleDependencyId,


                PredecessorId = d.PredecessorActivityId,


                SuccessorId = d.SuccessorActivityId,


                Type = MapType(d.DependencyType),


                ProjectInfoId = d.ProjectInfoId

            };

        }





        public ScheduleDependency ToEntity()
        {

            return new ScheduleDependency
            {

                ScheduleDependencyId = Id,


                PredecessorActivityId = PredecessorId,


                SuccessorActivityId = SuccessorId,


                DependencyType = MapType(Type),


                ProjectInfoId = ProjectInfoId

            };

        }







        private static Kendo.Mvc.UI.DependencyType MapType(
            ExceedERP.Core.Domain.ProjectManagement.DependencyType t)
        {

            switch (t)
            {

                case ExceedERP.Core.Domain.ProjectManagement.DependencyType.StartToStart:

                    return Kendo.Mvc.UI.DependencyType.StartStart;



                case ExceedERP.Core.Domain.ProjectManagement.DependencyType.FinishToFinish:

                    return Kendo.Mvc.UI.DependencyType.FinishFinish;



                case ExceedERP.Core.Domain.ProjectManagement.DependencyType.StartToFinish:

                    return Kendo.Mvc.UI.DependencyType.StartFinish;



                default:

                    return Kendo.Mvc.UI.DependencyType.FinishStart;

            }

        }







        private static ExceedERP.Core.Domain.ProjectManagement.DependencyType MapType(
            Kendo.Mvc.UI.DependencyType t)
        {

            switch (t)
            {

                case Kendo.Mvc.UI.DependencyType.StartStart:

                    return ExceedERP.Core.Domain.ProjectManagement.DependencyType.StartToStart;



                case Kendo.Mvc.UI.DependencyType.FinishFinish:

                    return ExceedERP.Core.Domain.ProjectManagement.DependencyType.FinishToFinish;



                case Kendo.Mvc.UI.DependencyType.StartFinish:

                    return ExceedERP.Core.Domain.ProjectManagement.DependencyType.StartToFinish;



                default:

                    return ExceedERP.Core.Domain.ProjectManagement.DependencyType.FinishToStart;

            }

        }

    }

}