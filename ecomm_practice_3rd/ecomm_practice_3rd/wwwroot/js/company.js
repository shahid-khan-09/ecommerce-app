var dataTable;
$(document).ready(function () {
    loadDataTable();
})
function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "ajax": {
            "url": "/Admin/Company/GetAll"
        },
        "columns": [
            { "data": "name", "width": "10%" },
            { "data": "streetAddress", "width": "15%" },
            { "data": "city", "width": "15%" },
            { "data": "state", "width": "9%" },
            { "data": "phoneNumber", "width": "15%" },
            { "data": "postalCode", "width": "15%" },
            {
                "data": "isAuthorizedCompany",
                "render": function (data) {
                    if (data) {
                        return ` <input type="checkbox" checked disabled/>`;
                    }
                    else {
                        return `<input type="checkbox" disabled/>`;
                    }
                }
            },
            {
                "data": "id",
                "render": function (data) {
                    return `
                    <div class="text-center">
                     <div class="d-flex justify-content-center" style="gap: 10px;">
                     <a href="/Admin/Company/Upsert/${data}" class="btn btn-success"><i class="fas fa-edit"></i> &nbsp; Edit</a>
                     <a onclick=Delete('/Admin/Company/Delete/${data}') class="btn btn-danger"> <i class="fas fa-trash-alt"></i> &nbsp; Delete</a>
                     </div>
                     </div>
                    `;
                },
                "width":"20%"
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