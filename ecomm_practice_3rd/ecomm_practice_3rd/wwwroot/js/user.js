var dataTable;
$(document).ready(function () {
    loadDataTable();
});
function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "ajax": {
            "url": "/Admin/User/GetAll"
        },
        "columns": [
            { "data": "name", "width": "15%" },
            { "data": "email", "width": "15%" },
            { "data": "phoneNumber", "width": "15%" },
            { "data": "company.name", "width": "15%" },
            { "data": "role", "width": "15%" },
            {
                "data": {
                    id: "id", lockoutEnd: "lockoutEnd"    //data object have 2 members..>id  >lockoutEnd
                },
                "render": function (data) {
                    var today = new Date().getTime();   //fetch current date or time  |getTime= show in miliseconds
                    var lockout = new Date(data.lockoutEnd).getTime();  //it fetch the LockoutEnd date from database  | assume user lock on April 4 |date will change in miliseconds
                    if (lockout > today) {  //assume today=april 3 | lockout=april 5,(5>3)=till lock  |  when (5>6)=skip if code and go inside else and unlock
                        //user Locked
                        return `
                        <div class="text-center">
                        <a class="btn btn-danger" onclick=LockUnlock('${data.id}')> Unlock </a>
                        </div>
                        `;
                    }
                    else {
                        //user unlock
                        return `
                        <div class="text-center">
                       <a class="btn btn-success" onclick=LockUnlock('${data.id}')> Lock </a>
                       </div> 
                       `;

                    }
                }
            }
        ]
    })
}
function LockUnlock(id) {
    //alert(id);
    $.ajax({
        url: "/Admin/User/LockUnlock",
        type: "POST",    // becz HTTP is a standard method and according to covention it always be in Block letters
        data: JSON.stringify(id),   // Convert ID into JSON string bcz server only understands JSON or string data
        contentType: "application/json",  // Tell server that the data we are sending, is in JSON format
        success: function (data) {
            if (data.success) {
                toastr.success(data.message);
                dataTable.ajax.reload();
            }
            else {
                toastr.error(data.message);

            }
        }
    })
}