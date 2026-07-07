var dataTable;

$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "pageLength": 3,
        "ajax": {
            "url": "/Customer/Home/GetAll"
        },
        "columns": [
            {
                "data": null,
                "render": function (data) {
                    return `
                    <div class="p-2">
                        <div class="p-1" style="border:1px solid #008cba; border-radius: 5px;">
                            <div class="card" style="border:0px;">
                                <img src="${data.imageUrl}" class="card-img-top rounded" style="height:250px; object-fit:cover;" />
                                <div class="pl-1">
                                    <p class="card-title h5"><b style="color:#2c3e50">${data.title}</b></p>
                                    <p class="card-title text-primary">by <b>${data.author}</b></p>
                                </div>
                                <div style="padding-left:5px;">
                                    <p>List Price: <strike><b>$${data.listPrice.toFixed(2)}</b></strike></p>
                                </div>
                                <div style="padding-left:5px;">
                                    <p style="color:maroon">As low as: <b>$${data.price100.toFixed(2)}</b></p>
                                </div>
                                <div class="mt-2">
                                    <a href="/Customer/Home/Details/${data.id}" class="btn btn-primary form-control">Details</a>
                                </div>
                            </div>
                        </div>
                    </div>`;
                },
                "width": "100%"
            }
        ],
        "dom": '<"toolbar">frtip',
        "paging": true,
        "ordering": false,
        "info": false,
        "language": {
            "emptyTable": "No products found"
            
        }
    });

    // Custom Dropdown inject karna
    $("div.toolbar").html(`
        <div class="inline-block mb-2">
            <span class="mr-2" style="color:white;">Search By:</span>
            <select id="searchFilter" class="form-control-sm border" style="width:150px; cursor:pointer;">
                <option value="all">All</option>
                <option value="title">Title</option>
                <option value="author">Author</option>
            </select>
        </div>
    `);

    // Custom Search Logic
    $.fn.dataTable.ext.search.push(
        function (settings, data, dataIndex) {
            var filterType = $('#searchFilter').val();
            var searchTerm = $('.dataTables_filter input').val().toLowerCase();

            // Original data object fetch karna
            var rowData = dataTable.row(dataIndex).data();
            var title = rowData.title.toLowerCase();
            var author = rowData.author.toLowerCase();

            if (filterType === "title") {
                return title.includes(searchTerm);
            } else if (filterType === "author") {
                return author.includes(searchTerm);
            } else {
                // 'All' ke liye title ya author dono check karega
                return title.includes(searchTerm) || author.includes(searchTerm);
            }
        }
    );

    // Jab dropdown change ho ya search box me type karein, table refresh ho
    $('#searchFilter, .dataTables_filter input').on('change keyup', function () {
        dataTable.draw();
    });
}