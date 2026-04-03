//let currentListId = 0;

//$(document).ready(function () {

//    loadLists();

//    // ADD LIST
//    $("#addListBtn").click(function () {
//        let name = $("#listName").val().trim();

//        if (name === "") return;

//        $.ajax({
//            url: "/TaskList/AddList",
//            type: "POST",
//            contentType: "application/json",
//            data: JSON.stringify({ name: name }),
//            success: function () {
//                $("#listName").val("");
//                loadLists();
//            }
//        });
//    });

//});
////edit
  
//$(document).on("click", ".editBtn", function () {
//    console.log("Edit clicked");

//    var id = $(this).data('id');
//    var name = $(this).data('name');

//    $("#modalListId").val(id);
//    $("#modalListName").val(name);

//    $('#editModal').modal('show');
//});

   
//$('#saveEdit').click(function () {
//        var id = $("#modalListId").val();
//        var name = $("#modalListName").val();

//        $.ajax({
//            url: '/TaskList/Update', 
//            type: 'POST',
//            data: { id: id, name: name },
//            success: function (response) {
               
//                $('#editModal').modal('hide');
//                loadLists();
//                alert('Updated successfully!');
//            },
//            error: function () {
//                alert('Error updating');
//            }
//        });
//    });





//function loadLists() {

//    $.get("/TaskList/GetLists", function (data) {

//        $("#listContainer").empty();

//        if (data.length === 0) {
//            $("#listTitle").text("No List");
//            return;
//        }

//        data.forEach((l, index) => {

//            //First list select Bydefault when user add task
//            if (index === 0 && currentListId === 0) {
//                currentListId = l.id;
//                $("#listTitle").text(l.name);

//                if (typeof loadTasks === "function") {
//                    loadTasks(); 
//                }
//            }

//            $("#listContainer").append(`
//                <li onclick="selectList(${l.id}, '${l.name}')">
//                    ${l.name}
//                </li>
//            `);
//        });

//    });
//}


//// SELECT LIST
//function selectList(id, name) {
//    currentListId = id;
//    $("#listTitle").text(name);

//    if (typeof loadTasks === "function") {
//        loadTasks(); 
//    }
//}