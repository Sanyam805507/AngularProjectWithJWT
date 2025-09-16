import { Component } from '@angular/core';
import { Employee } from '../employee';
import { EmployeeService } from '../employee.service';

@Component({
  selector: 'app-employee',
  templateUrl: './employee.component.html',
  styleUrl: './employee.component.scss'
})
export class EmployeeComponent {
employeeList:Employee[]=[];
newEmployee :Employee = new Employee();
editEmployee :Employee = new Employee();
constructor(private employeeService:EmployeeService){}
ngOnInit()
{
  this.getAll();
}
getAll()
{
  this.employeeService.getEmployee().subscribe(
    (Response)=>{
      this.employeeList=Response;
    },
    (error)=>{
      alert(error?.message);
    }
    );
}
saveClick()
{
  this.employeeService.saveEmployee(this.newEmployee).subscribe(
    (Response)=>{
      alert('data saved');
      this.getAll();
      this.newEmployee.name="";
      this.newEmployee.address="";
      this.newEmployee.salary="";
    },
    (error)=>{
     alert(error?.message);
    }
  )
}
editClick(emp:any)
{
  this.editEmployee = emp;
}
updateClick()
{
  this.employeeService.updateEmployee(this.editEmployee).subscribe(
    (Response)=>{
      alert('data Update')
      this.getAll();
    },
  (error)=>{
    alert(error?.message)
  }
  );
}
deleteClick(id:number)
{
  let ans =window.confirm("want to delete data ?");
  if (!ans)return;
  this.employeeService.deleteEmployee(id).subscribe(
    (Response)=>{
      alert('data delete')
        this.getAll();
    },
    (error)=>{
      alert(error?.message)
    }
  )
 }
}

