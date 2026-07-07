var dataTable;
$(document).ready(function () {
    loadDataTable();
})
function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "ajax": {
            "url": "/Admin/CoverType/GetAll"
        },
        "columns": [
            { "data": "name", "width": "70%" },
            {
                "data": "id",
                "render": function (data) {
                    return `
                    <div class="text-center">
                    <a href="/Admin/CoverType/Upsert/${data}" class="btn btn-info"> <i class="fas fa-edit"></i>&nbsp; Edit</a>
                    <a class="btn btn-danger" onclick=Delete('/Admin/Category/Delete/${data}')><i class="fas fa-trash-alt"></i>&nbsp; Delete</a>
                    </div>
                    `;
                }

            }
        ]
    })
}
function Delete(url) {
    /*alert(url);*/
    swal({
        title: "Wanna Delete Data",
        icon: "warning",
        text: "Delete Information",
        buttons: true,
        dangerModel: true     //shift the blue highlight focus from OK to CANCEL and turn RED button of OK
    }).then((willDelete) => {  //true or false
        if (willDelete) {
            $.ajax({
                url: url,
                type: "DELETE",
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
    })
}