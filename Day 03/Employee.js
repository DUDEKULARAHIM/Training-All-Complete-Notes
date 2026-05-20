function Employee(eid, ename, sal) {    // Constructor Function
                this.empId = eid;
                this.empName = ename;
                this.salary = sal;
                this.increment = function(amt) {
                    this.salary += amt;
                }
}
