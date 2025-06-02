
            var datatable;
            var idcustomer=1;
            var namecus='Khách Vãng Lai';
            var idban;
            var idbill;
            var paymenthod='Tiền Mặt';
            var tableprice;
            var kindtable;
            
       


    
    
        let selectedFile = null;  // Khởi tạo biến để lưu trữ file đã chọn
        // show tt bàn 
        function showdetail(ban,ten,nameform,maLoaiBan,action){
          
        
               // Dữ liệu cần gửi
               let data = {
                  "nameForm":nameform,
                   "maBan":ban,
                   "tenBan":ten,
                //    "loaiBan":kindtable,
                   "maLoaiBan":maLoaiBan,
                   "action": action
                   
                 };
               
            sessionStorage.setItem('Datadetail', JSON.stringify(data));
               // Sử dụng Fetch API để tải nội dung từ popup.html
               const updateProductPopup = document.getElementById('updateProductPopup');
          
               // Đổ nội dung HTML vào phần tử popup
              
              
                fetch('popup.html')
                .then(response => response.text()) // Chuyển đổi nội dung thành văn bản
                .then(html => {
                    updateProductPopup.innerHTML = html; // Đổ nội dung HTML vào phần tử popup

                    // Kiểm tra và thực thi script nếu nội dung popup đã được tải
                    if (document.getElementById('updateForm')) {  // Kiểm tra xem phần tử từ popup.html đã có mặt chưa
                        initPopupScript(); // Thực thi mã script của popup
                       
                    }

                    // Hiển thị popup sau khi nội dung đã được đổ vào
                    updateProductPopup.style.display = 'flex';

                    // Đặt sự kiện click cho nút đóng popup sau khi nó được tạo
                    const closePopupBtn = document.getElementById('closePopupBtn');
                    if (closePopupBtn) {
                        closePopupBtn.addEventListener('click', () => {
                            updateProductPopup.style.display = 'none'; // Ẩn popup
                            showtable();
                        });
                    }   
                    const imageElement = document.getElementById('product-img');
                    document.getElementById('changeImageBtn').addEventListener('click', function() {
                        const fileInput = document.createElement('input');
                        fileInput.type = 'file';
                        fileInput.accept = 'image/*';  // Chỉ cho phép chọn file ảnh
                        fileInput.click();
                    
                        fileInput.onchange = function(event) {
                            const file = event.target.files[0];  // Lấy file được chọn
                            if (file) {
                                // Hiển thị ảnh đã chọn
                                const reader = new FileReader();
                                reader.onload = function(e) {
                                    imageElement.src = e.target.result;  // Cập nhật thuộc tính src để hiển thị ảnh
                                    selectedFile = file;  // Lưu file vào biến thay vì data attribute
                                    // console.log(imageElement.dataset.file);
                                };
                                reader.readAsDataURL(file);  // Đọc nội dung file dưới dạng URL
                            }
                        };
                    });
                    
                    const add = document.getElementById('addBtn');    
                    add.addEventListener('click', function() {

                        document.getElementById('tenBan').style.display='block';
                        document.getElementById('actionBtn').textContent="AddLB";
                        document.getElementById('loaiBan').disabled = true;
                    const tenloaiban= document.querySelector('label[for="tenBan"]');
                    tenloaiban.style.display='block';
                    tenloaiban.textContent='Tên Loại Bàn ';
                    add.style.display='none';
                    }); 
                    const update = document.getElementById('actionBtn');
                    if (update) {
                        update.addEventListener('click', () => {
                           
                            switch (update.textContent) {
                                case "UpdateBan":
                                    updatetb();
                                    break; // Kết thúc case
                                case "AddLB":
                                    addktb();
                                    break;
                                case "UpdateLB":
                                    updatektb();
                                    break;
                                case "AddBan":
                                  addtable();
                                    break;
                                default:
                                 alert( "chưa làm gì :))))");
                            }
                        });
                    }
                    
                            
                })
                .catch(error => {
                    console.error('Đã xảy ra lỗi khi tải popup.html:', error);
                });
        }

        // showwcustumer trạng khách hàng
        async function showallcus() {
            const updateProductPopup = document.getElementById('updateProductPopup');
          
            fetch('custumer.html')
            .then(response => response.text()) // Chuyển đổi nội dung thành văn bản
            .then(html => {
                updateProductPopup.innerHTML = html; // Đổ nội dung HTML vào phần tử popup
                if (document.querySelector('.cus-container')) {  // Kiểm tra xem phần tử từ popup.html đã có mặt chưa
             
                datacustumer();
                }
                updateProductPopup.style.display = 'flex';
                document.getElementById('addCustomerBtn').addEventListener('click', function () {
                    document.getElementById('customerModal').style.display = 'flex';
                    document.getElementById('saveCustomerBtn').textContent="Add";
                    document.querySelector('h2').textContent='Khách Hàng Mới';

                });
                
                document.getElementById('closeModalBtn').addEventListener('click', function () { 
                    resetcus();
                    datacustumer();
                });
            
             const save= document.getElementById('saveCustomerBtn');
           
             if(save){
                save.addEventListener('click', function () { 
                    const name= document.getElementById('customerName').value
                    const phone=document.getElementById('customerPhone').value
                    const email=document.getElementById('customerEmail').value
                    switch (save.textContent) {
                        case "Update":
                            updatecustomer(name,phone,email);
                          
                            break; // Kết thúc case
                        case "Add":
                            addcustomer(name,phone,email);
                            break;
                        default:
                         alert( "chưa làm gì :))))");
                    }

                });
             }

            })
            .catch(error => {
                console.error('Đã xảy ra lỗi khi tải popup.html:', error);
            });
        }
        //show datacus
        async function datacustumer() {
            const data = await getdataFromAPI(`http://localhost:5062/api/KhachHang/All`);
            const tbody=document.getElementById('customerTable');
            tbody.innerHTML="";
            data.forEach((item) => {
                const row = document.createElement('tr');
    
                const stt = document.createElement('td');
                stt.textContent = item.maKhachHang
                row.appendChild(stt);
    
                const tenKhachHang = document.createElement('td');
                tenKhachHang.textContent = item.hoTen;
                row.appendChild(tenKhachHang);
    
                const soDienThoai = document.createElement('td');
                soDienThoai.textContent = item.soDienThoai;
                row.appendChild(soDienThoai);
    
                const email = document.createElement('td');
                email.textContent = item.email;
                row.appendChild(email);
    
                const soDiemTichLuy = document.createElement('td'); 
                soDiemTichLuy.textContent = item.soDiemTichLuy;
                row.appendChild(soDiemTichLuy);

                const edit = document.createElement("td");
                const img = document.createElement('img');
                img.src = "img/edit_file_25px.png"
                edit.appendChild(img);
                img.style.marginInlineStart='20px';
                img.addEventListener('click', async function(){
                    document.getElementById('customerModal').style.display = 'flex';
                    showdetailcus(item);
                    } );
                row.appendChild(edit);
                row.addEventListener('dblclick',async function() {
                    document.getElementById('updateProductPopup') .style.display = 'none'; 
                    ShowCustomer(item.maKhachHang);
                 
                })
                tbody.appendChild(row);
            });

        }
        // resetdetail
        async function resetcus() {
            document.getElementById('customerName').value="";
            document.getElementById('customerPhone').value="";
            document.getElementById('customerEmail').value="";
            document.getElementById('customerModal').style.display = 'none';
        }

        //hiển thị chi tiết tt khách hàng 
        async function showdetailcus(data) {

            if(data){
                document.getElementById('customerName').value=data.hoTen;
                document.getElementById('customerPhone').value=data.soDienThoai;
                document.getElementById('customerEmail').value=data.email;
                document.getElementById('saveCustomerBtn').textContent="Update";
                document.querySelector('h2').textContent=`Update ${data.hoTen}`;

            }else{
                alert("có lỗi")
            }  
        }
        //sửa kh
        async function updatecustomer(hoTen,sdt,email) {
            const apibookUrl = 'http://localhost:5062/api/KhachHang/updatekh';
            // Dữ liệu cần gửi
            let databook = {           
              "hoTen":hoTen,
              "soDienThoai": sdt,
              "email":email,
            };
            sendDataToApi(apibookUrl,databook).then(returndata=>{
              if(returndata){
             showdetailcus(returndata);
              }
            })
            
        }
        //theenm khách hnagf 
        async function addcustomer(hoTen,sdt,email) {
            const apibookUrl = 'http://localhost:5062/api/KhachHang/add';
            // Dữ liệu cần gửi
            let databook = {           
              "hoTen":hoTen,
              "soDienThoai": sdt,
              "email":email,
            };
            sendDataToApi(apibookUrl,databook).then(returndata=>{
              if(returndata){
                alert("thêm thahf công");
              }
            })
            
        }
        // update bàn 
        async function updatetb() {
            const apibookUrl = 'http://localhost:5062/api/Ban/updateban';
              // Dữ liệu cần gửi
              let databook = {           
                "maBan":Number(document.getElementById('maBan').value) ,
                "tenBan": document.getElementById('tenBan').value,
                "maLoaiBan": Number(document.getElementById('loaiBan').value),
              };
              sendDataToApi(apibookUrl,databook).then(returndata=>{
                if(returndata){
                    returndata.nameForm=`sửa bàn ${returndata.tenBan}`;
                    returndata.action="UpdateBan";
                initPopupScript(returndata);
                }
              })
        }        

        async function addtable() {
            const apibookUrl = 'http://localhost:5062/api/Ban/addBan';
              // Dữ liệu cần gửi
              let databook = {           
                "tenBan": document.getElementById('tenBan').value,
                "maLoaiBan": Number(document.getElementById('loaiBan').value),
              };
              sendDataToApi(apibookUrl,databook).then(returndata=>{
                if(returndata){
                    returndata.nameForm=`Sửa bàn ${returndata.tenBan}`;
                    returndata.action="AddBan";
                initPopupScript(returndata);
                }
              })
        }        


        //update loại bàn 
        async function updatektb() {
                    // Tạo lại một đối tượng FormData mới mỗi lần nhấn nút
                    const formData = new FormData();
                    
                    // Lấy thông tin từ form4
                  
                    const loaiBanSelect = document.getElementById('loaiBan');
                    const maLoaiBan = loaiBanSelect.value;  // Lấy value của option được chọn
                    const tenLoaiBan = loaiBanSelect.options[loaiBanSelect.selectedIndex].text;  // Lấy text của option được chọn
            
                    const giaTheoGio = document.getElementById('giaTheoGio').value;  // Lấy giá trị từ input number
                    const mieuTa = document.getElementById('ghiChu').value;  // Lấy nội dung từ textarea
                    const imageElement = document.getElementById('product-img');
                                // Thêm file ảnh vào FormData (chuẩn bị gửi lên API)
                    // Thêm file ảnh vào FormData (chuẩn bị gửi lên API)
                    if (selectedFile) {  // Sử dụng biến `selectedFile` thay vì `dataset`
                        formData.append('Image', selectedFile);  // Thêm file ảnh vào FormData
                    } else {
                        console.error("Chưa có file ảnh được chọn hoặc không tìm thấy dữ liệu file.");
                    }

                    // Kiểm tra nội dung FormData
                 
                    // Chuẩn bị FormData
                    formData.append('maLoaiBan', maLoaiBan);
                    formData.append('tenLoaiBan', tenLoaiBan);
                    formData.append('giaTheoGio', giaTheoGio);
                    formData.append('mieuTa', mieuTa);
            
                    // Gửi dữ liệu lên API
                  
                  const result= await sendToApibyPut(formData,'http://localhost:5062/api/Ban/updateLoaiBan');
                  popupkindtb(result,maLoaiBan);
            
                  alert("thành công");
                    
        }

        //add loại bàn 
        //update loại bàn 
        async function addktb() {
            // Tạo lại một đối tượng FormData mới mỗi lần nhấn nút
            const formData = new FormData();
            
            // Lấy thông tin từ form
            const loaiBanSelect = document.getElementById('tenBan').value;
            const giaTheoGio = document.getElementById('giaTheoGio').value;  // Lấy giá trị từ input number
            const mieuTa = document.getElementById('ghiChu').value;  // Lấy nội dung từ textarea
    
            // Thêm file ảnh vào FormData (chuẩn bị gửi lên API)
            if (selectedFile) {  // Sử dụng biến `selectedFile` thay vì `dataset`
                formData.append('Image', selectedFile);  // Thêm file ảnh vào FormData
            } else {
                console.error("Chưa có file ảnh được chọn hoặc không tìm thấy dữ liệu file.");
            }
            // Chuẩn bị FormData
          
            formData.append('tenLoaiBan', loaiBanSelect);
            formData.append('giaTheoGio', giaTheoGio);
            formData.append('mieuTa', mieuTa);
    
            // Gửi dữ liệu lên API
          const result= await sendDataToApi('http://localhost:5062/api/Ban/addLoaiBan',formData);
          popupkindtb(result,1);
    
          alert("thành công");
            
        }

        //reset tt
        function resetbill() {
        const addproducts =  document.querySelector('.addproduct');
        const orderDetails = document.getElementById("order-details");

            document.getElementById("bill-id").textContent = "0";
                document.getElementById("table-id").textContent = "0";
                document.getElementById("start-time").textContent = "0";
                document.getElementById("duration").textContent = "0";
                document.getElementById("total-amount").textContent = "0";
                document.getElementById("total").textContent = "0";
                addproducts.style.display='none'

           
                orderDetails.innerHTML = ""; // Xóa nội dung cũ
    
        }

       //hàm tính thời gian và tiền bàn 
        function startPlayTimeCounter(ngayLap,giaTheoGio,total) {
            const startTime = new Date(ngayLap); // Chuyển đổi ngayLap thành đối tượng Date

            function updatePlayTime() {
                const currentTime = new Date(); // Lấy thời gian hiện tại
                const timeDifference = currentTime - startTime; // Tính sự chênh lệch thời gian bằng mili giây

                // Chuyển đổi sự chênh lệch thành giờ và phút
                const hours = Math.floor(timeDifference / (1000 * 60 * 60));
                const minutes = Math.floor((timeDifference % (1000 * 60 * 60)) / (1000 * 60));
                var decimalHours = Number(hours) + (Number(minutes) / 60);
                if(decimalHours<0.5){
                    decimalHours=0.5
                }
                // Đảm bảo rằng giaTheoGio là một số
                const hourlyRate = Number(giaTheoGio);

                // Tính thành tiền
                const totalAmount = decimalHours * hourlyRate;
                const sumtotal=Number(total)+Number(totalAmount);
            // Hiển thị kết quả dưới dạng số giờ
            const formattedTime = decimalHours.toFixed(2);

            // Cập nhật nội dung của thẻ div có ID 'duration'
            document.getElementById("duration").textContent = formattedTime;

            // Cập nhật thành tiền bàn 
            document.getElementById("total-amount").textContent =totalAmount.toLocaleString() ;
            document.getElementById("total").textContent = sumtotal.toLocaleString();
       
            }

            // Gọi hàm cập nhật lần đầu tiên khi hàm được gọi
            updatePlayTime();
       
       
            // Cập nhật mỗi phút
            setInterval(updatePlayTime, 60000); // 60000 ms = 1 phút
       
  
        }
        // Hàm lấy thông tin của bàn từ API
        async function getdataFromAPI(api) {
            const response = await fetch(api);
            const data = await response.json();
            return data;
        }
        //hàm hiển thị thông tin khách hàng của trnag kh
        async function ShowCustomer(maKhachHang) {
            const customers = await getdataFromAPI(`http://localhost:5062/api/KhachHang/All`);
           
           const customerifor= document.getElementById('customer-info')
           customerifor.innerHTML="";
           const payifor= document.getElementById('payment-method')
            if(customers){
                customers.forEach(customers => {
                    const customer= document.createElement('option');
                    customer.value = customers.maKhachHang;
                    customer.text = customers.hoTen;
                    customerifor.appendChild(customer);        
                });
                customerifor.addEventListener('change', function() {
                        idcustomer= this.value;   
                        namecus = this.options[this.selectedIndex].text;    
                })
            }
            if(maKhachHang){
                const defaultLoaiBan =customers.find(item => item.maKhachHang == maKhachHang);
                if (defaultLoaiBan) {
                 
                    customerifor.value = defaultLoaiBan.maKhachHang;  // Đặt giá trị mặc định cho select
                    idcustomer= defaultLoaiBan.maKhachHang;   
                    namecus = defaultLoaiBan.hoTen;    
                  
                }
            };
            payifor.addEventListener('change', function() {
                        paymenthod=this.textContent;        
                })

        }
        // Hàm hiển thị thông tin bàn đang được sd
        async function showTableInfo(maHoaDon,giaTheoGio) {
            if (maHoaDon!==0){
                const tableInfo = await getdataFromAPI(`http://localhost:5062/api/HoaDon/Gethd/${maHoaDon}`);
               
             var total=0;
            if (tableInfo) {
                document.getElementById("bill-id").textContent = tableInfo.maHoaDon;
                document.getElementById("table-id").textContent = tableInfo.tenBan;
                idbill=tableInfo.maHoaDon;
                idban=tableInfo.maBan;
                document.getElementById("start-time").textContent = new Date(tableInfo.ngayLap).toLocaleTimeString();
            
                
                
                const orderDetails = document.getElementById("order-details");
                orderDetails.innerHTML = ""; // Xóa nội dung cũ

                tableInfo.cTHDViewModels.forEach(order => {
                    const row = document.createElement("tr");
                    
                    const gia=order.giaBan/order.soLuong;
                  
                    const renmove = document.createElement("td");
                    const img = document.createElement('img');
                    img.src = "img/trash_25px.png"
                    renmove.appendChild(img);
                    img.style.marginInlineStart='20px';
                    img.addEventListener('click', async function(){
                       await removeitem(order.maSanPham,gia);
                        showproducts();
                        } );
                    row.appendChild(renmove);


                    const nameCell = document.createElement("td");
                    nameCell.textContent = `${order.tenSanPham}`;  // Bạn có thể thay đổi cách hiển thị tên sản phẩm nếu có API sản phẩm
                    row.appendChild(nameCell);
    
                    const quantityCell = document.createElement("td");
                    quantityCell.textContent = order.soLuong;
                   
                    row.appendChild(quantityCell);
    
                    const amountCell = document.createElement("td");
                    amountCell.textContent = `${order.giaBan.toLocaleString()} VNĐ`;
                    row.appendChild(amountCell);
                    total+=Number(order.giaBan)
                    orderDetails.appendChild(row);
                });
                startPlayTimeCounter(tableInfo.ngayLap,giaTheoGio,total); // Gọi hàm tính thời gian chơi
            }
            }else resetbill();
                  
        }
        // show laoij bàn 
        async function showkindtable(data) {
              //thong tin type table 
              var selectedLoaiBan='all';
              var selectedtt='all';
              const selectElement = document.getElementById('loai-ban');
              const add = document.getElementById('tinh-trang-ban');
              selectElement.innerHTML='';
              add.innerHTML='';
             
              const uniqueLoaiBanMap = new Map(data.map(item => [item.maLoaiBan, {
                maLoaiBan: item.maLoaiBan,
                tenLoaiBan: item.tenLoaiBan,
                giaTheoGio: item.giaTheoGio,
                duongDanHinhAnh: item.duongDanHinhAnh,
                mieuTa: item.mieuTa
              }]));
              
              // Chuyển đổi Map thành mảng các đối tượng chỉ chứa 5 thuộc tính cần thiết
              const uniqueLoaiBan = Array.from(uniqueLoaiBanMap.values());
             
              const first = document.createElement('option');
              first.value = 'all';
              first.text = 'Tất Cả';
              kindtable=uniqueLoaiBan;
            
              selectElement.appendChild(first);

                uniqueLoaiBan.forEach(loaiBan => {
                    const option = document.createElement('option');
                    option.value = loaiBan.tenLoaiBan;
                    option.text = loaiBan.tenLoaiBan;
                    selectElement.appendChild(option);
                 
                   
                });
              
                 selectElement.addEventListener('change', function() {
                  selectedLoaiBan = this.value;
                  filter(selectedLoaiBan,selectedtt,data)
                 
                });

                const tinhTrang = [...new Set(data.map(item => item.tinhTrang))];
              
                tinhTrang.forEach(tinhTrang => {
                    const condition = document.createElement('option');
                    condition.value = tinhTrang;
                    condition.text = tinhTrang;
                    add.appendChild(condition);
                });
              
                add.addEventListener('change', function() {
                        selectedtt = this.value;
                        filter(selectedLoaiBan,selectedtt,data)
                })
        }
        //hàm hiển thị bàn 
        async function showtable(inport){
         resetbill();
         const pay = document.getElementById('thanhtoan');
     
        const Tablecontent = document.getElementById('tablecontent');
        Tablecontent.innerHTML = ''; // Xóa nội dung cũ
        const addproducts =  document.querySelector('.addproduct');

            pay.style.display='none';
        
        var data;
        if(inport){
          data=inport;
        }
        else{
            data = await getdataFromAPI(`http://localhost:5062/api/Ban/GetALLBan`);
            showkindtable(data);
                   
        }
     
        data.forEach(table => {
                    // Tạo thẻ div cho mỗi bàn và add event click
            const tableCard = document.createElement('div');
            tableCard.className = 'table-card';
            tableCard.addEventListener('click', () => {
          
                showTableInfo(table.maHoaDon,table.giaTheoGio)
                tableprice=Number(table.giaTheoGio);
                        if (table.tinhTrang != 'Trống') {
                            pay.style.display = 'block'; 
                            addproducts.style.display='block'
                        } else {
                            pay.style.display = 'none'; 
                            addproducts.style.display='none'
                        }

       
            } );
            //nếu bàn trống thì viền xanh ko thì đỏ
            if (table.tinhTrang !== 'Trống') {
                tableCard.classList.add('red-border');
              
            }
                 // Thêm tên  bàn
            const type = document.createElement('h3');
            type.textContent = table.tenBan;
            tableCard.appendChild(type);        

            // Thêm hình ảnh bàn
            const img = document.createElement('img');
            img.src = table.duongDanHinhAnh.slice(1); // URL ảnh bàn từ API
            tableCard.appendChild(img);
              
            // Thêm tên loại bàn
            const name = document.createElement('p');
            name.textContent = table.tenLoaiBan;
            tableCard.appendChild(name);
            
            // Thêm giá
            const price = document.createElement('p');
            price.textContent = `${table.giaTheoGio} VNĐ / 1h`;
            tableCard.appendChild(price);
            
            // Thêm nút Chi Tiết
            const detailButton = document.createElement('button');
            detailButton.textContent = 'Chi Tiết';
            detailButton.addEventListener('click', () => {
      
        showdetail(table.maBan,table.tenBan,`Chi tiết: ${table.tenBan}`,table.maLoaiBan,"UpdateBan");
                   
                })
            tableCard.appendChild(detailButton);
            
            if (table.tinhTrang === 'Trống') {
                const bookButton = document.createElement('button');
                bookButton.textContent = 'book bàn';
                bookButton.addEventListener('click', () => {
                    tableCard.classList.add('red-border');
                    bookButton.style.display = 'none'; // Ẩn nút book bàn sau khi nhấn
                    booktable(table.maBan);
                   
                } );
                
                tableCard.appendChild(bookButton);
            } 
            // Thêm thẻ bàn vào container
            Tablecontent.appendChild(tableCard);
            
                });   

                pay.addEventListener('click', () => {
                  ThanhToan();
           
            } );
        }
        //hàm lọc tt bàn theo dk
        function filter(loaiBan,trangthai,data) {
        var filteredBans;
        if(loaiBan!='all'&&trangthai!='all'){
           filteredBans = data.filter(item =>item.tinhTrang===trangthai && item.tenLoaiBan === loaiBan);
        } else if(loaiBan!='all'&&trangthai=='all'){
           filteredBans = data.filter( item =>item.tenLoaiBan === loaiBan);
         
        }else if(loaiBan=='all'&&trangthai!='all'){
         filteredBans = data.filter(item =>item.tinhTrang===trangthai);
        }else  filteredBans= data;

        showtable((filteredBans));

        }
        //hàm gửi request
        async function sendDataToApi(url, data,requireAuth = true) {
            try {
                let options = {
                    method: 'POST',
                    body: data  // Đặt body là dữ liệu được truyền vào (có thể là JSON hoặc FormData)
                };
        
                // Nếu data không phải là FormData, thiết lập Content-Type là application/json
                if (!(data instanceof FormData)) {
                    options.headers = {
                       
                        'Content-Type': 'application/json'
                    };
                    const jwtToken = JSON.parse(sessionStorage.getItem('jwt'));
                       // Nếu cần JWT cho yêu cầu này và token tồn tại, thêm vào header
                if (requireAuth && jwtToken) {
                    // const decoded = jwt.verify(jwtToken, 'ourVeryStrongSecretKeyThatIsLongEnough123456');
                    
                    options.headers['Authorization'] = `Bearer ${jwtToken}`;
                }
                    options.body = JSON.stringify(data);  // Chuyển đổi data thành chuỗi JSON
                  
                }
                const response = await fetch(url, options);
        
                if (!response.ok) {
                    // Nếu có lỗi từ server
                    console.error("Lỗi khi gửi dữ liệu:", response.statusText);
                    return null;
                }
        
                // Kiểm tra Content-Type của response
                const contentType = response.headers.get('Content-Type');
        
                if (contentType && contentType.includes('application/json')) {
                    // Nếu response là JSON
                    const responseData = await response.json();
                    return responseData;
                } else {
                    // Nếu response là một chuỗi
                    const responseData = await response.text();
                    alert(responseData);
                    return responseData;
                }
            } catch (error) {
                // Nếu có lỗi kết nối
                console.error("Có lỗi xảy ra:", error);
                return null;
            }
        }
        
     
        //hàm thanh toán 
        async function ThanhToan() {
            const apiUrl = "http://localhost:5062/api/HoaDon/thanhtoan";
         //   const timepay=Number(document.getElementById('duration').textContent) ;
            // Dữ liệu cần gửi
            let data = {
                "maHoaDon": Number(idbill),
                "maBan":Number(idban) ,
                "soGioChoi":Number(document.getElementById('duration').textContent) ,
                "thanhTien":  parseFloat(document.getElementById('total').textContent.replace(/,/g, '')),
                "maKhachHang":Number(idcustomer), 
                "tenKhachHang":namecus,
                "hinhThucThanhToan":paymenthod,
                
              };
            
            // Gọi hàm để gửi dữ liệu và nhận dữ liệu trả về từ API
            sendDataToApi(apiUrl, data).then(responseData => {
                if (responseData) {

            // Nếu có dữ liệu trả về từ API, cập nhật dữ liệu và thực hiện các xử lý khác
            let tongTienBan = parseFloat(document.getElementById('total-amount').textContent.replace(/,/g, ''))  ;
            responseData.tongTienBan = tongTienBan;
            responseData.giaTheoGio=tableprice;     
            responseData.hoTen="hoten";     
      
              sessionStorage.setItem('invoiceData', JSON.stringify(responseData));
           printBill();

            // document.getElementById('updateProductPopup').style.visibility = 'hidden';
         showtable();      
  

            }
   
                });
        }    
    // Hàm in bill.html
   async function printBill() {
        const billContent = document.getElementById('updateProductPopup');
        fetch('bill.html')
            .then(response => response.text()) // Chuyển đổi phản hồi thành văn bản
            .then(html => {
               
             
              if(billContent){
                billContent.innerHTML = html;
               
              }else alert("lỗi ");
               
                if( document.querySelector('.invoice') ){
                    showbill();
               
                }
               
                billContent.style.display = 'flex';  // Đảm bảo nó vẫn được render trên trang
    
                 window.print(); // Lệnh in

                 window.onafterprint = function() {
                 
                    billContent.style.display = 'none'; // Ẩn thẻ billContent
                  
                };
            })
            .catch(error => {
                console.error('Lỗi khi tải bill.html:', error);
            });
       
    }
    async function showbill() {
        const data = JSON.parse(sessionStorage.getItem('invoiceData'));
        if(data){
          
            document.getElementById('nguoiBanHang').textContent = data.taiKhoanThanhToan +data.hoTen;
            document.getElementById('maHoaDon').textContent = data.maHoaDon;
            document.getElementById('ngayLap').textContent = new Date(data.ngayLap).toLocaleString();
            document.getElementById('tenKhachHang').textContent = data.tenKhachHang;
            document.getElementById('hinhThucThanhToan').textContent = data.hinhThucThanhToan;
    
            const tbody = document.getElementById('chiTietHoaDon');
            let tongTien = 0;
                    const row = document.createElement('tr');
    
                    const stt = document.createElement('td');
                    stt.textContent = 1;
                    row.appendChild(stt);
    
                    const tenSanPham = document.createElement('td');
                    tenSanPham.textContent ='dịch vụ ' + data.tenBan;
                    row.appendChild(tenSanPham);
    
                    const soLuong = document.createElement('td');
                    soLuong.textContent = data.soGioChoi +" h";
                    row.appendChild(soLuong);
    
                    const donGia = document.createElement('td');
                    donGia.textContent = data.giaTheoGio + "VNd";
                    row.appendChild(donGia);
    
                    const thanhTien = document.createElement('td');
                    thanhTien.textContent = data.tongTienBan.toLocaleString() + " VND";
                  
                    row.appendChild(thanhTien);
    
                    tbody.appendChild(row);
    
    
            data.cthd.forEach((item, index=1) => {
                const row = document.createElement('tr');
    
                const stt = document.createElement('td');
                stt.textContent = index + 1;
                row.appendChild(stt);
    
                const tenSanPham = document.createElement('td');
                tenSanPham.textContent = item.tenSanPham;
                row.appendChild(tenSanPham);
    
                const soLuong = document.createElement('td');
                soLuong.textContent = item.soLuong;
                row.appendChild(soLuong);
    
                const donGia = document.createElement('td');
                donGia.textContent = item.giaBan/item.soLuong + " VND";
                row.appendChild(donGia);
    
                const thanhTien = document.createElement('td');
                const tien =  item.giaBan;
                thanhTien.textContent = tien.toLocaleString() + " VND";
                row.appendChild(thanhTien);
                tbody.appendChild(row);
            });
    
            document.getElementById('tongTien').textContent = data.thanhTien.toLocaleString() + " VND";
        }else {
            alert("không có dữ liệu");
        }
    }
        //hàm book bàn 
        async function booktable(idtable) {
            const apibookUrl = "http://localhost:5062/api/HoaDon/addbill";
              // Dữ liệu cần gửi
              let databook = {           
                "MaBan":idtable
              };
              sendDataToApi(apibookUrl,databook).then(returndata=>{
                if(returndata){
                    showtable();
                    resetbill();
                }
              })
        }        
        //show sản phẩm 
        async function showproducts() {
            const productcontents = document.getElementById('tablecontent');
            productcontents.innerHTML = ''; // Xóa nội dung cũ

            const data = await getdataFromAPI(`http://localhost:5062/api/SanPham/All`);
            if(data){
                data.forEach(product => {
                const productCard = document.createElement('div');
                productCard.classList.add('product-card');

                const imagePlaceholder = document.createElement('div');
                imagePlaceholder.classList.add('image-placeholder');
                const img = document.createElement('img');
                //  img.src = product.pathImg;
                 var path=  product.pathImg.slice(1);
                 img.src = path;
                imagePlaceholder.appendChild(img);

                const number = document.createElement('div');
                number.classList.add('number');
                number.innerText = product.soLuongTon;
                imagePlaceholder.appendChild(number);

                const productName = document.createElement('div');
                productName.classList.add('product-name');
                productName.innerText = product.tenSanPham;

                const productSubname = document.createElement('div');
                productSubname.classList.add('product-subname');
                productSubname.innerText = product.gia;

                const addToCartButton = document.createElement('button');
                addToCartButton.classList.add('add-to-cart');
                addToCartButton.innerText = 'Thêm vào Rỏ Hàng';             


                addToCartButton.addEventListener('click',async function() {
                      
                     await additem(Number( product.maSanPham),Number(product.gia));
                     
                      showproducts();
                        
                    });

                
                productCard.appendChild(imagePlaceholder);
                productCard.appendChild(productName);
                productCard.appendChild(productSubname);
                productCard.appendChild(addToCartButton);

                productcontents.appendChild(productCard);
              
            });
            }else console.log("ko có data")
          
           
        }
        //add item
        async function additem(idsp,giasp) {
            const apibookUrl = "http://localhost:5062/api/HoaDon/additem";
            // Dữ liệu cần gửi
            let dataitem = {           
                "MaHoaDon" : Number(idbill),  
                "MaSanPham" : idsp ,
                "SoLuong" : 1,
                "GiaBan": giasp,
            };
             sendDataToApi(apibookUrl,dataitem).then(returndata=>{
              if(returndata){
                
                showTableInfo(dataitem.MaHoaDon,tableprice);
              }
            })
        } 

        //xóa sp khỏi hd
        async function removeitem(idsp,giasp) {
            const apibookUrl = "http://localhost:5062/api/HoaDon/additem";
            // Dữ liệu cần gửi
            let dataitem = {           
                "MaHoaDon" : Number(idbill),  
                "MaSanPham" : idsp ,
                "SoLuong" : -1,
                "GiaBan": giasp,
            };
              sendDataToApi(apibookUrl,dataitem).then(returndata=>{
              if(returndata){
                
                showTableInfo(dataitem.MaHoaDon,tableprice);
              }
            })
        } 
   
        // Hàm khởi tạo script cho nội dung của popup
       async function initPopupScript(datainset) {
        var Datadetails;
        if(datainset){
             Datadetails = datainset
        }else{
             Datadetails = JSON.parse(sessionStorage.getItem('Datadetail'));
        }
        
            const  data = await getdataFromAPI(`http://localhost:5062/api/Ban/GetALLLoaiBan`);  
         
        const maban= document.getElementById('maBan');
        const tenban= document.getElementById('tenBan');
        const action= document.getElementById('actionBtn');
        if(!Datadetails.maLoaiBan){
            Datadetails.maLoaiBan=1;
        } 
        popupkindtb(data,Datadetails.maLoaiBan);
            if (Datadetails) {
             
                document.getElementById('nameform').textContent = Datadetails.nameForm;
                action.textContent=Datadetails.action
                if(Datadetails.maBan){
                   tenban.value = Datadetails.tenBan; 
                   maban.value = Datadetails.maBan; 
                   document.getElementById('changeImageBtn').style.display='none';
                   document.getElementById('ghiChu').setAttribute('readonly', true);
                   document.getElementById('giaTheoGio').setAttribute('readonly', true);
                   document.getElementById('addBtn').style.display='none';;    
                }else{
                    tenban.style.display='none';
                    maban.style.display='none';
                    document.querySelector('label[for="maBan"]').style.display='none';
                    document.querySelector('label[for="tenBan"]').style.display='none';
                }   
            }
         
        }

        async function popupkindtb(data,maLoaiBan) {
            const kindtable = document.getElementById('loaiBan');
            kindtable.innerHTML='';   
            data.forEach(data => {
                const Kinds = document.createElement('option');
                Kinds.value = data.maLoaiBan;   
                Kinds.text = data.tenLoaiBan;
                kindtable.appendChild(Kinds);
            });
            const defaultLoaiBan =data.find(item => item.maLoaiBan == maLoaiBan);
            if (defaultLoaiBan) {
                kindtable.value = defaultLoaiBan.maLoaiBan;  // Đặt giá trị mặc định cho select
                document.getElementById('giaTheoGio').value = defaultLoaiBan.giaTheoGio;
                document.querySelector('.price-display').textContent = defaultLoaiBan.giaTheoGio.toLocaleString('vi-VN') + " VNĐ";
                document.getElementById('product-img').src = defaultLoaiBan.duongDanHinhAnh.slice(1);
                document.getElementById('ghiChu').value = defaultLoaiBan.mieuTa;
            }
            kindtable.addEventListener('change', function () {
                const selectedLoaiBan = data.find(item => item.maLoaiBan == this.value);
                if (selectedLoaiBan) {
                    document.getElementById('giaTheoGio').value = selectedLoaiBan.giaTheoGio;
                    document.querySelector('.price-display').textContent = selectedLoaiBan.giaTheoGio.toLocaleString('vi-VN') + " VNĐ";
                    document.getElementById('product-img').src = selectedLoaiBan.duongDanHinhAnh.slice(1);
                    document.getElementById('ghiChu').value = selectedLoaiBan.mieuTa;
                }
            });
        }
        //hàm gửi bằng put
        async function sendToApibyPut(Data,url) {
            try {
                const response = await fetch(url, {
                    method: 'PUT',  // Hoặc 'PUT' tùy theo yêu cầu API của bạn
                    body: Data,
                });

                if (!response.ok) {
                    throw new Error(`HTTP error! status: ${response.status}`);
                }

                const result = await response.json();
               return result
            } catch (error) {
                console.error('Lỗi khi gửi dữ liệu lên API:', error);
            }

        }
        //login
        async function login() {
            url="http://localhost:5062/api/TaiKhoan/login";
            let data = {
                "TaiKhoan": document.getElementById('acount').value,
                "MatKhau":  document.getElementById('password').value,
              };
            sendDataToApi(url,data,false).then(responseData => {
                if (responseData) {
                    sessionStorage.setItem('jwt', JSON.stringify(responseData.check));
                     window.location.href = 'main.html';
                   
                }
                });
        
        }

        //showttbill
        async function showallbill() {
            const data = await getdataFromAPI(`http://localhost:5062/api/HoaDon/GetAllBil`);
         
            const tbody=document.getElementById('historyTable');
            tbody.innerHTML="";
            data.forEach((item) => {
                const row = document.createElement('tr');
    
                const stt = document.createElement('td');
                stt.textContent = item.maHoaDon;
                row.appendChild(stt);

                const edit = document.createElement("td");
                edit.textContent ="In Hóa Đơn";
                edit.style.cursor= 'pointer';
                edit.addEventListener('click',()=>{
                        printbillag(item.maHoaDon,item.giaTheoGio,item.hoTen);
                });
                row.appendChild(edit);
    
                const date = document.createElement('td');
                date.textContent = item.ngayLap;
                row.appendChild(date);
    
                const tenban = document.createElement('td');
                tenban.textContent = item.tenBan;
                row.appendChild(tenban);
    
                const time = document.createElement('td');
                time.textContent = item.soGioChoi;
                row.appendChild(time);
    
                const cus = document.createElement('td'); 
                cus.textContent = item.tenKhachHang;
                row.appendChild(cus);

                const hoten = document.createElement('td'); 
                hoten.textContent = item.hoTen;
                row.appendChild(hoten);

                const thanhTien = document.createElement('td'); 
                thanhTien.textContent = item.thanhTien;
                row.appendChild(thanhTien);

                const thanhtoan = document.createElement('td'); 
                thanhtoan.textContent = item.hinhThucThanhToan;
                row.appendChild(thanhtoan);
                // row.addEventListener('dblclick',async function() {
                //     document.getElementById('updateProductPopup') .style.display = 'none'; 
                //     ShowCustomer(item.maKhachHang);
                 
                // })
                tbody.appendChild(row);
            });
       
            var thanhtoan='all';
            var nhanvien='all';
            const selectElement = document.getElementById('payment-method');
            const add = document.getElementById('employee-type');
            selectElement.innerHTML='';
            add.innerHTML='';
         
            const kindpay = [...new Set(data.map(item => item.hinhThucThanhToan))];
            const first = document.createElement('option');
            first.value = 'all';
            first.text = 'Tất Cả';
            selectElement.appendChild(first);

             kindpay.forEach(hinhThucThanhToan => {
                  const option = document.createElement('option');
                  option.value = hinhThucThanhToan;
                  option.text = hinhThucThanhToan;
                  selectElement.appendChild(option);
               
                 
              });
            
               selectElement.addEventListener('change', function() {
                thanhtoan = this.value;
               
               
              });

              const HoTen = [...new Set(data.map(item => item.hoTen))];
              const one = document.createElement('option');
              one.value = 'all';
              one.text = 'Tất Cả';
              add.appendChild(one);
  
              HoTen.forEach(hoTen => {
                  const condition = document.createElement('option');
                  condition.value = hoTen;
                  condition.text = hoTen;
                  add.appendChild(condition);
              });
            
              add.addEventListener('change', function() {
                nhanvien = this.value;
                  
              })    

        }
        async function printbillag(maHoaDon,tableprice,hoTen) {
         
            const data=await getdataFromAPI(`http://localhost:5062/api/HoaDon/GetHoaDonWithDetails/${maHoaDon}`);
           if(data){
         
          
            data.tongTienBan = Number(tableprice)*Number(data.soGioChoi);
            data.giaTheoGio=tableprice; 
            data.hoTen=hoTen;
          
            sessionStorage.setItem('invoiceData', JSON.stringify(data));
            printBill();
           }else{
            alert('ko có hd');
           }

        }
        if(document.querySelector('.history-container')){
 
           showallbill();
          
        }

        //chạy hàm formlogin
        if(document.querySelector('.login-container')){
 
            const btn= document.getElementById('login-btn');
         
            btn.addEventListener('click',()=>{
                login();
            });
          
        }
        //chay hàm 
        
        if(document.querySelector('.tinhtrangban')){
            const jwtToken = JSON.parse(sessionStorage.getItem('jwt'));
            console.log(jwtToken);
         
            const addetai = document.getElementById('addetai');

            addetai.addEventListener('click', () => {
              showdetail(null,null,"thêm loại bàn",1,"UpdateLB");
            });
            
            const addtb = document.getElementById('addtb');

            addtb.addEventListener('click', () => {
              showdetail("id","","thêm bàn",1,"AddBan");
            });
            ShowCustomer();
            showtable();
            const cus = document.getElementById('edit');

            cus.addEventListener('click', () => {
              showallcus()
            });
            //add event cho 2 nút thêm dv
             const pay = document.getElementById('thanhtoan');
          
            const complete =  document.getElementById("complete");
            complete.addEventListener('click', () => {
                showtable();
                pay.style.display='block';
                } );
            const addtocart =  document.getElementById("addtocart");
            addtocart.addEventListener('click',  function() {
            showproducts();
                    } ); 
        }
      