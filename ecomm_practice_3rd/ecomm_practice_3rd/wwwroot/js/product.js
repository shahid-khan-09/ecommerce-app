var dataTable;
$(document).ready(function () {
    loadDataTable()
})
function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "ajax": {
            "url":"/Admin/Product/GetAll"
        },
        "columns": [
            {"data":"title","width":"15%"},
            {"data":"description","width":"15%"},
            {"data":"isbn","width":"15%"},
            {"data":"author","width":"15%"},
            {"data":"price","width":"15%"},
            {
                "data": "id",
                "render": function (data) {
                    return `
                    <div class="text-center">
                    <a href="/Admin/Product/Upsert/${data}" class="btn btn-success"><i class="fas fa-edit"></i>&nbsp; EDIT</a>
                    <a  class="btn btn-danger" onclick=Delete('/Admin/Product/Delete/${data}')><i class="fas fa-trash-alt"></i>&nbsp; DELETE</a>
                    </div>
                    `;
                }
            }
        ]
    })
}
function Delete(url) {
    swal({
        title: "Delete Record..🤷‍♂️",
        icon: "warning",
        text: "Do you really wanna to remove your data....??",
        buttons: true,
        dangerMode: true
    }).then((willDelte) => {
        if (willDelte) {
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