module dut(input logic [7:0] data, output logic [3:0] count);
  function automatic [3:0] popcount(input logic [7:0] value);
    integer i;
    begin
      popcount = 0;
      for(i=0; i<8; i=i+1)
        popcount = popcount + value[i];
    end
  endfunction
  assign count = popcount(data);
endmodule

module tb;
  logic [7:0] data;
  logic [3:0] count;
  integer i,j,expected;
  dut u(data,count);
  initial begin
    for(i=0;i<256;i=i+1) begin
      data=i; expected=0;
      for(j=0;j<8;j=j+1) expected=expected+data[j];
      #1;
      if(count!==expected) $fatal(1, "data=%0h expected=%0d got=%0d",data,expected,count);
    end
    $display("SVSPRINT_PASS popcount");
    $finish;
  end
endmodule
